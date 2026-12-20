"""Separate hinge travel and endpoint tails without changing the original level."""
from pathlib import Path
import wave
import numpy as np
from scipy.io import wavfile
from door import SR, TRAVEL

root = Path(__file__).resolve().parent
dest = root.parents[1]/'Assets/World/Audio01/Resources/UnitDoor'


def install():
    dest.mkdir(exist_ok=True)
    for name in ('Open','Close'):
        rate, x = wavfile.read(root/f'door_{name.lower()}.wav')
        assert rate == SR and x.ndim == 1 and x.dtype == np.int32
        travel, stop = np.split(x, [round(SR*TRAVEL)])
        travel[-96:] = travel[-96:]*np.linspace(1,0,96)
        stop[:12] = stop[:12]*np.linspace(0,1,12)
        for suffix, audio in (('Move',travel),('Stop',stop)):
            data = audio.astype('<i4').view('u1').reshape(-1,4)[:,1:].tobytes()
            with wave.open(str(dest/f'{name}{suffix}.wav'),'wb') as f:
                f.setparams((1,3,SR,0,'NONE','not compressed'))
                f.writeframes(data)


if __name__ == '__main__':
    install()
