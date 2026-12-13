Shader "Custom/Baldi28Vignette" {
Properties {
		_NumberTex ("28 Repeating Texture", 2D) = "white" {}
		_ColorDarkBlue ("Dark Blue Base", Color) = (0.01,0.05,0.22,0.85)
		_ColorCyan ("Dark Cyan Accent", Color) = (0,0.45,0.65,0.85)
		_TextColor ("28 Text Color", Color) = (0.15,0.95,1,0.9)
		_ScrollSpeed ("28 Fly Right Speed", Float) = 3.5
		_Tiling ("28 Grid Tiling (X, Y)", Vector) = (8,12,0,0)
		_VignettePower ("Edge Focus Power", Range(0.2, 3)) = 1.2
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
sampler2D _NumberTex;float4 _ColorDarkBlue,_ColorCyan,_TextColor,_Tiling;float _ScrollSpeed,_VignettePower;
fixed4 frag(v2f i):SV_Target{float2 uv=i.uv;float e=saturate(pow(length(uv-.5)*1.7,max(_VignettePower,.01)));
float t=tex2D(_NumberTex,frac(uv*_Tiling.xy-float2(_Time.y*_ScrollSpeed,0))).a;
float4 c=lerp(_ColorDarkBlue,_ColorCyan,noise(uv*4+_Time.y));c=lerp(c,_TextColor,t*.7);c.a*=e*i.col.a;return c;}
ENDCG
} 
}
}
