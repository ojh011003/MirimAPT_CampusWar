"""Render and read back five 24-bit PCM masters."""
import wave
from pathlib import Path
import numpy as np
import steps, door, rain

SR = 48000
OUT = Path(__file__).parent
PEAK = dict(guard_step=-6, resident_step=-9, door_open=-6, door_close=-4, courtyard_rain=-13)


def master(name, samples, stereo=False, loop=False):
    x = np.asarray(samples, dtype=float).reshape(len(samples), -1)
    loop = loop or name == 'courtyard_rain'
    assert x.shape[1] == (2 if loop or stereo else 1) and np.isfinite(x).all()
    x = x - x.mean(axis=0)
    if not loop:
        x[:48] *= np.linspace(0, 1, 48)[:, None]
        x[-960:] *= np.linspace(1, 0, 960)[:, None]
    peak = np.max(np.abs(x))
    assert peak > 0
    x *= 10**(PEAK[name]/20)/peak
    pcm = np.rint(x * 8388608).astype('<i4')
    dest = OUT / (name + '.wav')
    with wave.open(str(dest), 'wb') as w:
        w.setparams((x.shape[1], 3, SR, 0, 'NONE', 'not compressed'))
        w.writeframes(pcm.view('u1').reshape(-1, 4)[:, :3].tobytes())
    with wave.open(str(dest), 'rb') as w:
        assert w.getparams()[:4] == (x.shape[1], 3, SR, len(x))
        raw = np.frombuffer(w.readframes(len(x)), dtype='u1').reshape(-1, 3)
    q = raw.astype('i4') @ [1, 256, 65536]
    q = ((q ^ 8388608) - 8388608).reshape(x.shape)
    assert np.array_equal(q, pcm) and 0 < np.abs(q).max() < 8388607
    if loop:
        jump = np.abs(x[-1]-x[0])/np.diff(x, axis=0).std(axis=0)
        print('join / rms delta', jump)
        assert jump.max() < 4
    else:
        assert not q[[0,-1]].any()
    print(name, len(x)/SR, 's, peak', PEAK[name], 'dBFS, rms', round(20*np.log10(x.std()), 2))


if __name__ == '__main__':
    remaining = set(PEAK)
    for source in (steps, door, rain):
        for name, samples in source.render():
            remaining.remove(name)
            master(name, samples)
    assert not remaining
