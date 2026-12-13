Shader "Custom/MenuStorm" {
Properties {
		_NightColor ("Night Blue", Color) = (0.006,0.012,0.045,1)
		_CloudColor ("Dark Cyan Clouds", Color) = (0.018,0.095,0.14,1)
		_LitColor ("Lightning Sky Color", Color) = (0.22,0.48,0.62,1)
		_Flash ("Lightning Flash", Range(0, 1)) = 0
		_StrikeX ("Strike X", Range(0, 1)) = 0.5
		_Seed ("Strike Seed", Float) = 1
		_AnimTime ("Animation Time", Float) = 0
		_CloudSpeed ("Cloud Speed", Range(0, 1)) = 0.018
		_CloudScale ("Cloud Scale", Range(1, 8)) = 3
		_BoltWidth ("Bolt Core Width In Pixels", Range(0.5, 12)) = 2.5
		_GlowWidth ("Bolt Glow Width In Pixels", Range(5, 120)) = 38
		_BoltJitter ("Bolt Jaggedness", Range(0, 0.2)) = 0.075
		_BranchStrength ("Branch Strength", Range(0, 1)) = 0.55
		_GrainStrength ("Background Grain", Range(0, 0.15)) = 0.018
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
float4 _NightColor,_CloudColor,_LitColor;float _Flash,_StrikeX,_Seed,_AnimTime,_CloudSpeed,_CloudScale,_BoltWidth,_GlowWidth,_BoltJitter,_BranchStrength,_GrainStrength;
fixed4 frag(v2f i):SV_Target{float2 p=i.uv*_CloudScale+float2(_AnimTime*_CloudSpeed*8,0);float n=noise(p)*.6+noise(p*2.3)*.3+noise(p*5)*.1;
float3 c=lerp(_NightColor.rgb,_CloudColor.rgb,smoothstep(.3,.8,n));c=lerp(c,_LitColor.rgb,_Flash*n);
float x=_StrikeX+(noise(float2(i.uv.y*11,_Seed))-.5)*_BoltJitter*2+(noise(float2(i.uv.y*43,_Seed))-.5)*_BoltJitter*.5;
float d=abs(i.uv.x-x)*_ScreenParams.x;float bx=x+(1-i.uv.y-.4)*.18*step(i.uv.y,.6);float d2=abs(i.uv.x-bx)*_ScreenParams.x;
float b=smoothstep(_BoltWidth,0,d)+exp(-d/max(_GlowWidth,1))*.5+smoothstep(_BoltWidth,0,d2)*_BranchStrength*step(i.uv.y,.6);
c+=b*_Flash*float3(.7,.9,1);c+=(hash(i.uv*900+frac(_AnimTime))-.5)*_GrainStrength;return fixed4(c,i.col.a);}
ENDCG
} 
}
}
