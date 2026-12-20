import fs from 'node:fs';
import path from 'node:path';
import { randomUUID } from 'node:crypto';

const [source, target, voice] = process.argv.slice(2);
const rate = 24000;
const bytes = fs.readFileSync(source);
if (bytes.length % 2) throw Error('Incomplete PCM sample');
const signal = Float32Array.from({length: bytes.length / 2}, (_, i) => bytes.readInt16LE(i * 2) / 32768);
let first = signal.findIndex(x => Math.abs(x) > 0.004);
let last = signal.findLastIndex(x => Math.abs(x) > 0.004);
if (first < 0) throw Error('Silent clip');
const dry = signal.slice(Math.max(0, first - 480), last + 1201);
let out = dry;
if (voice === 'verse') {
    // Dual overlapping read heads lower pitch without slowing the line.
    out = new Float32Array(dry.length + 5400);
    const ratio = 2 ** (-5 / 12);
    let seed = 1234567, breath = 0;
    for (let i = 0; i < out.length; i++) {
        let low = 0;
        for (const offset of [0, 0.5]) {
            const phase = (i * (1 - ratio) / 1440 + offset) % 1;
            const sample = i - 840 - phase * 1440;
            const j = Math.floor(sample);
            low += ((dry[j] || 0) + ((dry[j + 1] || 0) - (dry[j] || 0)) * (sample - j))
                * Math.sin(Math.PI * phase) ** 2;
        }
        seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
        breath = 0.55 * breath + 0.45 * (seed / 2147483648 - 1);
        const x = dry[i] || 0;
        const envelope = Math.max(0, Math.sin(i / 1840) + 0.45 * Math.sin(i / 723)) * Math.sqrt(Math.abs(x));
        out[i] = Math.tanh(1.15 * (x + 0.36 * low + 0.06 * breath * envelope))
            + 0.14 * (dry[i - 1176] || 0) + 0.09 * (dry[i - 2328] || 0) + 0.05 * (dry[i - 4536] || 0);
    }
}
let energy = 0, active = 0, peak = 0;
for (const x of out) {
    peak = Math.max(peak, Math.abs(x));
    if (Math.abs(x) > 0.006) { energy += x * x; active++; }
}
if (!active) throw Error('No active speech');
const gain = Math.min(0.89 / peak, 0.126 / Math.sqrt(energy / active));
const wav = Buffer.alloc(44 + out.length * 2);
wav.write('RIFF'); wav.writeUInt32LE(wav.length - 8, 4); wav.write('WAVEfmt ', 8);
wav.writeUInt32LE(16, 16); wav.writeUInt16LE(1, 20); wav.writeUInt16LE(1, 22);
wav.writeUInt32LE(rate, 24); wav.writeUInt32LE(rate * 2, 28); wav.writeUInt16LE(2, 32);
wav.writeUInt16LE(16, 34); wav.write('data', 36); wav.writeUInt32LE(wav.length - 44, 40);
out.forEach((x, i) => wav.writeInt16LE(Math.round(x * gain * 32767 * Math.min(1, i / 96, (out.length - i - 1) / 120)), 44 + i * 2));
fs.mkdirSync(path.dirname(target), {recursive: true});
const temp = target + '.' + randomUUID() + '.tmp';
try {
    fs.writeFileSync(temp, wav, {flag: 'wx'});
    fs.linkSync(temp, target);
} finally { fs.rmSync(temp, {force: true}); }
