Shader "Custom/MenuStormVignette" {
Properties {
		_MainTex ("UI Texture", 2D) = "white" {}
		_DarkBlue ("Dark Blue", Color) = (0.005,0.018,0.1,1)
		_DarkCyan ("Dark Cyan", Color) = (0,0.16,0.19,1)
		_Strength ("Vignette Strength", Range(0, 1)) = 0.8
		_StaticStrength ("Static Strength", Range(0, 1)) = 0.18
		_AnimTime ("Animation Time", Float) = 0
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
float4 _DarkBlue,_DarkCyan;float _Strength,_StaticStrength,_AnimTime;
fixed4 frag(v2f i):SV_Target{float e=smoothstep(.25,.75,length(i.uv-.5));float n=hash(floor(i.uv*float2(320,180))+floor(_AnimTime*18));
float3 c=lerp(_DarkBlue.rgb,_DarkCyan.rgb,i.uv.y)+n*_StaticStrength*.5;return fixed4(c,saturate(e*_Strength+n*_StaticStrength*.25)*i.col.a);}
ENDCG
} 
}
}
