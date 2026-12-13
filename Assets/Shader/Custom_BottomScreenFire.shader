Shader "Custom/BottomScreenFire" {
Properties {
		_MainTex ("UI Texture", 2D) = "white" {}
		_BaseColor ("Bottom Color", Color) = (0.55,0.025,0.015,1)
		_MiddleColor ("Middle Color", Color) = (1,0.18,0.015,1)
		_TipColor ("Flame Tip Color", Color) = (1,0.65,0.08,1)
		_CoreColor ("Hot Core Color", Color) = (1,0.95,0.55,1)
		_Height ("Average Screen Height", Range(0.1, 0.9)) = 0.48
		_Variation ("Flame Height Variation", Range(0, 0.4)) = 0.19
		_FlameCount ("Flames Across Screen", Range(3, 40)) = 14
		_Speed ("Animation Speed", Range(0, 5)) = 1.2
		_Turbulence ("Flame Turbulence", Range(0, 1)) = 0.55
		_EdgeSoftness ("Tip Softness", Range(0.001, 0.15)) = 0.035
		_Opacity ("Overall Opacity", Range(0, 1)) = 0.95
}
SubShader {
Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
Pass {
Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.col=v.color;return o;}
float4 _BaseColor,_MiddleColor,_TipColor,_CoreColor;float _Height,_Variation,_FlameCount,_Speed,_Turbulence,_EdgeSoftness,_Opacity;
fixed4 frag(v2f i):SV_Target{float t=_Time.y*_Speed;float x=i.uv.x*_FlameCount+(noise(float2(i.uv.x*9,i.uv.y*5-t*3))-.5)*_Turbulence*2;
float h=_Height+(noise(float2(x,t*2))-.5)*2*_Variation;float a=smoothstep(h+_EdgeSoftness,h-_EdgeSoftness,i.uv.y);
float k=saturate(i.uv.y/max(h,.001));float4 c=lerp(_BaseColor,_MiddleColor,saturate(k*2));c=lerp(c,_TipColor,saturate(k*2-1));
c=lerp(c,_CoreColor,saturate((.45-k)*2)*noise(float2(x*2,i.uv.y*8-t*5)));c.a=a*_Opacity*i.col.a;return c;}
ENDCG
} 
}
}
