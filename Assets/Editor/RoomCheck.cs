using UnityEngine;
using UnityEditor;
using System.IO;
public static class RoomCheck {
 [MenuItem("IT Magnate/Preview all rooms")]
 public static void Preview(){
  var room=new RoomView();
  var atlas=Resources.Load<Texture2D>("levels");
  var hud=Resources.Load<Texture2D>("hud");
  var tutorial=Resources.Load<Texture2D>("tutorial");
  var previous=RenderTexture.active;
  var tile=RenderTexture.GetTemporary(420,420,0);
  var sheet=new Texture2D(1260,840,TextureFormat.RGBA32,false);
  for(int n=0;n<6;n++){
   Graphics.Blit(room.Get(n-1,tutorial,hud,atlas),tile);
   RenderTexture.active=tile;
   sheet.ReadPixels(new Rect(0,0,420,420),420*(n%3),420*(1-n/3));
  }
  RenderTexture.active=previous;
  RenderTexture.ReleaseTemporary(tile);
  sheet.Apply();
  Directory.CreateDirectory("Design");
  File.WriteAllBytes("Design/all-rooms.png",sheet.EncodeToPNG());
  Object.DestroyImmediate(sheet);
  room.Dispose();
 }
 public static void Run(){
  Preview();
  Export.Play();
 }
}
