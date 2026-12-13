Shader "Custom/Wave" {
Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_WaveSpeed ("Wave Speed", Float) = 3
		_WaveFrequency ("Wave Frequency", Float) = 10
		_WaveStrength ("Wave Strength", Range(0, 0.1)) = 0.02
}
SubShader {
Tags{"Queue"="Transparent" "RenderType"="Transparent"}
Pass {
Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.col=v.color;return o;}
sampler2D _MainTex;float4 _MainTex_ST;float _WaveSpeed,_WaveFrequency,_WaveStrength;
fixed4 frag(v2f i):SV_Target{float2 uv=TRANSFORM_TEX(i.uv,_MainTex);uv.x+=sin(uv.y*_WaveFrequency+_Time.y*_WaveSpeed)*_WaveStrength;return tex2D(_MainTex,uv)*i.col;}
ENDCG
} 
}
}
