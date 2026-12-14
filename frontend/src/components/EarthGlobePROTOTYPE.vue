<script setup lang="ts">
import * as THREE from 'three/webgpu';
import { Inspector } from 'three/addons/inspector/Inspector.js';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import earthImg from '../../public/assets/earth_lights_2048.png';
import earthSpecular from '../../public/assets/earth_specular_2048.jpg'
// recipe borrowed from: https://github.com/enderh3art/ztm-threejs-bootcamp

let camera : THREE.PerspectiveCamera, scene : THREE.Scene<THREE.Object3DEventMap>, renderer : THREE.WebGPURenderer, bulbMat : THREE.MeshStandardMaterial, hemiLight : THREE.HemisphereLight;
let ballMat : THREE.MeshStandardMaterial;
let previousShadowMap = false;

type hemilumType = 
    | '0.0001 lx (Moonless Night)'
    | '0.002 lx (Night Airglow)'
	| '0.5 lx (Full Moon)'
	| '3.4 lx (City Twilight)'
	| '50 lx (Living Room)'
	| '100 lx (Very Overcast)'
	| '350 lx (Office Room)'
	| '400 lx (Sunrise/Sunset)'
	| '1000 lx (Overcast)'
	| '18000 lx (Daylight)'
	| '50000 lx (Direct Sun)'

const hemiLuminousIrradiances : Record<hemilumType, number>= {
	'0.0001 lx (Moonless Night)': 0.0001,
	'0.002 lx (Night Airglow)': 0.002,
	'0.5 lx (Full Moon)': 0.5,
	'3.4 lx (City Twilight)': 3.4,
	'50 lx (Living Room)': 50,
	'100 lx (Very Overcast)': 100,
	'350 lx (Office Room)': 350,
	'400 lx (Sunrise/Sunset)': 400,
	'1000 lx (Overcast)': 1000,
	'18000 lx (Daylight)': 18000,
	'50000 lx (Direct Sun)': 50000
};

const params = {
	shadows: true,
	exposure: 0.68,
	hemiIrradiance: Object.keys( hemiLuminousIrradiances )[ 0 ] as hemilumType
};

function init() {
    camera = new THREE.PerspectiveCamera( 50, window.innerWidth / window.innerHeight, 0.1, 100 );
    camera.position.x = -4;
	camera.position.z = 4;
	camera.position.y = 2;

    scene = new THREE.Scene();

    const bulbGeometry = new THREE.SphereGeometry( 0.02, 16, 8 );
	bulbMat = new THREE.MeshStandardMaterial( {
		emissive: 0xffffee,
		emissiveIntensity: 1,
		color: 0x000000
	} );

    hemiLight = new THREE.HemisphereLight( 0xddeeff, 0x0f0e0d, 0.02 );
	scene.add( hemiLight );
    
    ballMat = new THREE.MeshStandardMaterial({
        color: 0xffffff,
        roughness: 0.5,
        metalness: 1.0
    });
    const textureLoader = new THREE.TextureLoader();
    textureLoader.load( earthImg, function ( map ) {
        map.anisotropy = 4;
        map.colorSpace = THREE.SRGBColorSpace;
        ballMat.map = map;
        ballMat.needsUpdate = true;
    } );
    textureLoader.load( earthSpecular, function ( map ) {
        map.anisotropy = 4;
        map.colorSpace = THREE.SRGBColorSpace;
        ballMat.metalnessMap = map;
        ballMat.needsUpdate = true;
    } );
    
    const ballGeometry = new THREE.SphereGeometry( 0.25, 32, 32 );
    const ballMesh = new THREE.Mesh( ballGeometry, ballMat );
    ballMesh.position.set( 1, 0.25, 1 );
    ballMesh.rotation.y = Math.PI;
    ballMesh.castShadow = true;
    scene.add( ballMesh );

    renderer = new THREE.WebGPURenderer();
	renderer.setPixelRatio( window.devicePixelRatio );
	renderer.setSize( window.innerWidth, window.innerHeight );
	renderer.setAnimationLoop( animate );
	renderer.shadowMap.enabled = true;
	renderer.toneMapping = THREE.ReinhardToneMapping;
	renderer.inspector = new Inspector();

    const controls = new OrbitControls( camera, renderer.domElement );
	controls.minDistance = 1;
	controls.maxDistance = 20;

    window.addEventListener( 'resize', () => {
        camera.aspect = window.innerWidth / window.innerHeight;
		camera.updateProjectionMatrix();
		renderer.setSize( window.innerWidth, window.innerHeight );
    } );

    function animate() {
        if ( params.shadows !== previousShadowMap ) {
            ballMat.needsUpdate = true;
            previousShadowMap = params.shadows
        }
    }

    hemiLight.intensity = hemiLuminousIrradiances[ params.hemiIrradiance ];
	
    const time = Date.now() * 0.0005;
	
    renderer.render( scene, camera );

    return renderer.domElement;
}
//renderer = ;
</script>

<template>
    <div>{{ init() }}</div>
</template>