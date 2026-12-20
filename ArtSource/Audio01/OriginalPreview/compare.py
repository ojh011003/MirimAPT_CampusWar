"""Audition only. No Unity files written."""
from pathlib import Path
import sys
import numpy as np
from scipy.io import wavfile
from scipy.signal import resample_poly

here = Path(__file__).resolve().parent
sys.path.insert(0, str(here.parent))
import opening_charge

rate, original = wavfile.read(here.parent/'OpeningPreview.wav')
sr, steps = wavfile.read(here/'Rush.wav')
assert (rate, sr) == (48000, 24000)
start = round(rate*6.88)
_, charge = next(opening_charge.render())
charge = charge/abs(charge).max() * 10**(-5/20) * .72
# Recover the original preview gain during the charge-only tail after RushVoice.
tail = slice(round(.68*rate), len(charge))
ref = charge[tail]
gain = np.dot(ref, original[start:][tail]/2**31)/np.dot(ref,ref)
mix = original.astype(float)/2**31
mix[start:start+len(charge)] -= gain*charge
old = resample_poly(steps.astype(float)/2**31,2,1)[:len(charge)]
old[-480:] *= np.linspace(1,0,480)
mix[start:start+len(old)] += gain*old
assert abs(mix).max()<1
out = np.rint(mix*2**31).astype('int32')
assert np.array_equal(original[:start],out[:start])
wavfile.write(here/'OriginalRushMix.wav',rate,out)
print(gain, abs(mix).max())
