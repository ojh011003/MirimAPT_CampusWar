# Run from project root. OpeningScene.Synthesize indices 1 (rush) and 0 (knock).
Add-Type -TypeDefinition @"
using System;
using System.IO;
public static class OpeningOriginals {
 public static void Export(string path,int index){
   const int rate=24000;
   int count=2*rate;
   var rng=new Random(1943);
   using(var w=new BinaryWriter(File.Create(path))){
     w.Write(0x46464952);w.Write(36+3*count);w.Write(0x45564157);
     w.Write(0x20746d66);w.Write(16);w.Write((short)1);w.Write((short)1);
     w.Write(rate);w.Write(3*rate);w.Write((short)3);w.Write((short)24);
     w.Write(0x61746164);w.Write(3*count);
     float noise=0;
     for(int i=0;i<count;i++){
       float t=i/(float)rate;
       noise=.78f*noise+.22f*((float)rng.NextDouble()*2-1);
       float d=index==0?.31f:.208f;
       float u=t%d;
       float y=t<d*(index==0?3:8)?(float)Math.Exp(-u*31)*(noise+.42f*(float)Math.Sin((index==0?3020:512)*u)+.19f*(float)Math.Sin(1400*u)):0;
       int pcm=(int)Math.Round(y*.47f*8388608);
       if(Math.Abs(pcm)>=8388608)throw new InvalidDataException();
       w.Write((byte)pcm);w.Write((byte)(pcm>>8));w.Write((byte)(pcm>>16));
     }
   }
 }
}
"@
[OpeningOriginals]::Export("ArtSource/Audio01/OriginalPreview/Rush.wav",1)
[OpeningOriginals]::Export("ArtSource/Audio01/OriginalPreview/Knock.wav",0)
