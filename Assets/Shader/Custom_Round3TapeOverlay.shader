Shader "Custom/Round3TapeOverlay" {
Properties {
		_MainTex ("UI Texture", 2D) = "white" {}
		_DarkBlue ("Dark Blue", Color) = (0.005,0.02,0.09,1)
		_DarkCyan ("Dark Cyan", Color) = (0,0.13,0.16,1)
		_EdgeStrength ("Edge Darkness", Range(0, 1)) = 0.6
		_StaticStrength ("Static", Range(0, 1)) = 0.15
		_ScanlineStrength ("Scanlines", Range(0, 1)) = 0.08
		_TrackingStrength ("Moving Tracking Bar", Range(0, 1)) = 0.25
		_TrackingSpeed ("Tracking Speed", Range(0, 2)) = 0.12
		_StaticSpeed ("Static Updates Per Second", Range(1, 60)) = 20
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
float4 _DarkBlue,_DarkCyan;float _EdgeStrength,_StaticStrength,_ScanlineStrength,_TrackingStrength,_TrackingSpeed,_StaticSpeed;
fixed4 frag(v2f i):SV_Target{float e=smoothstep(.3,.75,length(i.uv-.5))*_EdgeStrength;float n=hash(floor(i.uv*float2(400,240))+floor(_Time.y*_StaticSpeed));
float s=step(.5,frac(i.uv.y*240))*_ScanlineStrength;float bar=smoothstep(.04,0,abs(i.uv.y-frac(-_Time.y*_TrackingSpeed)))*_TrackingStrength;
float3 c=lerp(_DarkBlue.rgb,_DarkCyan.rgb,i.uv.y)+bar*n+n*_StaticStrength*.4;return fixed4(c,saturate(e+s+n*_StaticStrength*.3+bar*.5)*i.col.a);}
ENDCG
} 
}
}
