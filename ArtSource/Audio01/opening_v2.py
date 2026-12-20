"""Install the approved takes. Source WAVs stay in OriginalPreview."""
from pathlib import Path
from shutil import copyfile
import wave
import numpy as np
from scipy.io import wavfile
from scipy.signal import resample_poly

root = Path(__file__).resolve().parent
preview = root/'OriginalPreview'
dest = root.parents[1]/'Assets/World/Opening/Resources/OpeningAudio'


def install():
    for name in ('PanelOpen', 'Inspect', 'Repair', 'Breaker'):
        src = preview/'PanelV2'/f'{name}.wav'
        copyfile(src, dest/src.name)
        assert src.read_bytes() == (dest/src.name).read_bytes()

    # Preserve the original playback gain and 208 ms spacing. Cut before blackout.
    rate, original = wavfile.read(preview/'Rush.wav')
    assert rate == 24000
    rush = resample_poly(original.astype(float)/2**31, 2, 1)[:35520]
    rush[-480:] *= np.linspace(1,0,480)
    assert np.max(np.abs(rush)) < 1
    pcm = np.rint(rush*8388608).astype('<i4').view('u1').reshape(-1,4)[:,:3].tobytes()
    with wave.open(str(dest/'Charge.wav'),'wb') as out:
        out.setparams((1,3,48000,0,'NONE','not compressed'))
        out.writeframes(pcm)
    with wave.open(str(dest/'Charge.wav'),'rb') as check:
        assert check.readframes(check.getnframes()) == pcm


if __name__ == '__main__':
    install()
