# Preview the original OpeningScene.SynthesizeImpact at its playback gain.
Add-Type -TypeDefinition @"
using System;
using System.IO;
public static class OpeningImpactPreview {
 public static void Write(string file) {
  const int rate=24000, n=rate*3;
  var rng=new Random(1943);
  using(var w=new BinaryWriter(File.Create(file))) {
   w.Write(0x46464952);w.Write(36+n*3);w.Write(0x45564157);
   w.Write(0x20746d66);w.Write(16);w.Write((short)1);w.Write((short)1);
   w.Write(rate);w.Write(rate*3);w.Write((short)3);w.Write((short)24);
   w.Write(0x61746164);w.Write(n*3);
   float noise=0;
   for(int i=0;i<n;i++){
    float t=i/(float)rate;
    noise=.78f*noise+.22f*((float)rng.NextDouble()*2-1);
    double x=(.45*Math.Sin(380*t+11*Math.Sin(12*t))+noise)*Math.Exp(-5*t)+.08*Math.Sin(2*Math.PI*1840*t)*Math.Exp(-1.5*t);
    int q=(int)Math.Round(.47*x*8388608);
    w.Write((byte)q);w.Write((byte)(q>>8));w.Write((byte)(q>>16));
   }
  }
 }
}
"@
[OpeningImpactPreview]::Write((Join-Path $PSScriptRoot 'Impact.wav'))
