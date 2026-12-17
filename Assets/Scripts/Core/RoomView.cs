using UnityEngine;

// Pixel coordinates of the three vertical sections in the original artwork.
// The atlas uses top-left coordinates. UVs are independent of import resolution.
public sealed class RoomView {
 readonly Material projection=new Material(Resources.Load<Shader>("RoomProjection"));
 readonly RenderTexture surface=new RenderTexture(1024,1024,0,RenderTextureFormat.ARGB32);
 int last=-10;
 Texture lateRoom;
 void Map(float width,float height,Vector3 columns,Vector4 left,Vector4 middle,Vector4 right){
  projection.SetVector("_X",columns/width);
  projection.SetVector("_Left",left/height);
  projection.SetVector("_Middle",middle/height);
  projection.SetVector("_Right",right/height);
 }
 public RenderTexture Get(int id,Texture tutorial,Texture hud,Texture levels){
  if(last==id && surface.IsCreated())return surface;
  last=id;
  switch(id){
   case -1:
    Map(1254,1254,new Vector3(58,627,1193),new Vector4(370,833,833,878),new Vector4(58,577,1165,1223),new Vector4(370,833,833,878));break;
   case 0:
    Map(1024,1536,new Vector3(47,512,976),new Vector4(536,908,908,951),new Vector4(280,713,1201,1248),new Vector4(536,908,908,951));break;
   case 1:
    Map(1254,1254,new Vector3(26,311,598),new Vector4(165,437,437,447),new Vector4(5,280,614,624),new Vector4(165,420,420,430));break;
   case 2:
    Map(1254,1254,new Vector3(95,627,1159),new Vector4(356,829,829,844),new Vector4(26,610,1170,1188),new Vector4(356,829,829,844));break;
   case 3:
    Map(1254,1254,new Vector3(89,626,1160),new Vector4(354,808,808,829),new Vector4(45,540,1144,1167),new Vector4(354,808,808,829));break;
   default:
    Map(1254,1254,new Vector3(71,627,1178),new Vector4(330,823,823,842),new Vector4(13,649,1191,1210),new Vector4(332,827,827,844));break;
  }
  var previous=RenderTexture.active;
  if(id>=2)lateRoom=Resources.Load<Texture2D>(id==2?"senior":id==3?"director":"tycoon");
  projection.SetColor("_Trim",id==4?new Color(1,.7f,.28f):id==3?new Color(.2f,.94f,.81f):new Color(.65f,.45f,1));
  Graphics.Blit(id<0?tutorial:id==0?hud:id==1?levels:lateRoom,surface,projection);
  RenderTexture.active=previous;
  return surface;
 }
 public void Dispose(){
  surface.Release();
  if(Application.isPlaying){Object.Destroy(surface);Object.Destroy(projection);}
  else{Object.DestroyImmediate(surface);Object.DestroyImmediate(projection);}
 }
}

