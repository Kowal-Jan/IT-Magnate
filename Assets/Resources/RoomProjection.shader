Shader "ITMagnate/RoomProjection" {
 Properties { _MainTex ("Atlas", 2D) = "white" {} }
 SubShader {
  Cull Off ZWrite Off ZTest Always
  Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _Middle, _Left, _Right, _X;
   float4 _Trim;
   sampler2D _MainTex;
   fixed4 frag(v2f_img i):SV_Target {
    // All rooms share a 2:1 floor diamond. Constrain the walls, floor and
    // exposed slab separately so the back seam and front tip line up.
    float2 pos=float2(i.uv.x,1-i.uv.y)*1024;
    float dx=pos.x-512;
    float d=abs(dx)/480;
    float4 dst=float4(34,488,968,997)+float4(240,240,-240,-240)*d;
    if(d>1 || pos.y<dst.x || pos.y>dst.w) return 0;
    float4 src=lerp(_Middle,dx<0?_Left:_Right,d);
    float sx=lerp(_X.y,dx<0?_X.x:_X.z,d);
    float sy;
    if(pos.y<dst.y) sy=lerp(src.x,src.y,(pos.y-dst.x)/454);
    else if(pos.y<dst.z) sy=lerp(src.y,src.z,(pos.y-dst.y)/max(0.001,dst.z-dst.y));
    else {
     float depth=pos.y-dst.z;
     float light=dx<0?0.31:0.21;
     if(depth<2.5)light=.86;
     if(depth>26 || abs(dx)<1.5)light=.09;
     return float4(float3(.025,.025,.085)+_Trim.rgb*light,1);
    }
    return tex2Dlod(_MainTex,float4(sx,1-sy,0,0));
   }
   ENDCG
  }
 }
}
