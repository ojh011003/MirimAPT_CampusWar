import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { randomUUID } from 'node:crypto';
import { execFileSync } from 'node:child_process';

const dir = path.dirname(fileURLToPath(import.meta.url));
const load = name => JSON.parse(fs.readFileSync(path.join(dir, name), 'utf8'));
const profiles = load('profiles.json');
const acting = load('direction-v2.json');
const take = load('direction-v3.json');
const husky = process.argv.includes('--grandmother-husky');
const cache = path.resolve(dir, '../../Library/Voice');
const keyFile = path.join(cache, '.env.local');
const key = (fs.existsSync(keyFile) && fs.readFileSync(keyFile, 'utf8').match(/^OPENAI_API_KEY=(sk-[\w-]+)\s*$/m)?.[1]) || process.env.OPENAI_API_KEY;
if (!key) throw Error('OPENAI_API_KEY missing');
fs.mkdirSync(cache, {recursive:true});
for (const line of load('lines.json')) {
    if (husky && line.id !== 'MIR_01_08') continue;
    const profile = profiles.speakers[line.speaker];
    if (!profile.sampleIds.includes(line.id)) continue;
    const output = path.join(dir, 'auditions', husky ? 'grandmother-husky' : 'gpt-4o-mini-tts', line.speaker, line.id + '.wav');
    if (fs.existsSync(output)) continue;
    const instructions = [
        take.common.replace('<line>의 대사', '입력 대사'), acting.speakers[line.speaker], take.lines[line.id],
        husky ? '가까이서 들으면 모음에 살짝 거친 결이 묻어나는 쉰 목소리. ‘고마워’ 첫소리는 목이 조금 잠겨 낮고 까슬하게 걸렸다가 자연스럽게 풀린다. 잠깐 눈을 맞추고 커피를 권하는 뒷말은 작은 미소를 띠고 한 호흡으로 툭 건넨다. 쉰 음색 속에서도 자음은 또렷하게. 기침이나 헛기침 없이 대사만.' : ''
    ].join(' ');
    const res = await fetch('https://api.openai.com/v1/audio/speech', {
        method: 'POST', redirect: 'error', signal: AbortSignal.timeout(75000),
        headers: {Authorization: 'Bearer ' + key, 'Content-Type': 'application/json'},
        body: JSON.stringify({model:'gpt-4o-mini-tts', voice:profile.voice, input:line.text, instructions, response_format:'pcm'})
    });
    if (!res.ok) {
        const error = await res.json().catch(() => ({}));
        throw Error(line.id + ': HTTP ' + res.status + ' ' + (error.error?.code || 'speech request failed'));
    }
    const temp = path.join(cache, randomUUID() + '.pcm');
    try {
        fs.writeFileSync(temp, Buffer.from(await res.arrayBuffer()), {flag:'wx'});
        execFileSync(process.execPath, [path.join(dir, 'finish.mjs'), temp, output, profile.voice], {stdio:'inherit'});
        console.log('Saved', line.id);
    } finally { fs.rmSync(temp, {force:true}); }
}
