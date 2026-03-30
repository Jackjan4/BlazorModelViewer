//
// === Viewer ===
//
export async function subscribeCameraChange(viewer, dotNetRef) {
    viewer.addEventListener("camera-change", (event) => {
        dotNetRef.invokeMethodAsync("OnCameraChangeInternal", {
        });
    });
}

export async function subscribeLoad(viewer, dotNetRef) {
    viewer.addEventListener("load", (event) => {
        dotNetRef.invokeMethodAsync("OnLoadInternal", {
        });
    });
}

export async function getMaterialFromPoint(viewer, x, y) {

    const material = await viewer.materialFromPoint(x, y);
    if (!material) return null;

    return material;
}

export async function getMaterialByName(viewer, name) {

    const material = await viewer.model.getMaterialByName(name);
    if (!material) return null;

    return material;
}



export async function getAllMaterialNames(viewer) {

    const materials = viewer?.model?.materials;
    if (!materials || !Array.isArray(materials)) return [];

    return materials
        .map((m) => m?.name)
        .filter((name) => typeof name === "string" && name.length > 0);
}

export function getCameraOrbit(viewer) {
    const orbit = viewer.getCameraOrbit?.()?.toString?.();

    return orbit;
}

export function setCameraOrbit(viewer, orbit) {
    viewer.cameraOrbit = orbit;
}

export function getCameraTarget(viewer) {
    const target = viewer.getCameraTarget?.()?.toString?.();

    return target;
}

export function setCameraTarget(viewer, target) {
    viewer.cameraTarget = target;
}

export function getFov(viewer) {
    const target = viewer.getFieldOfView?.()?.toString?.();

    return target;
}

export function setFov(viewer, fov) {
    viewer.fieldOfView = fov;
}

export function setInterpolationDecay(viewer, decay) {
    viewer.interpolationDecay = decay;
}




//
// === Misc ===
//
export function getSymbol(target, name) {
    if (!target || !name) {
        return null;
    }

    const symbol = Object.getOwnPropertySymbols(target).find((sym) => sym.description === name);
    return symbol ? target[symbol] : null;
}



//
// === Material ===
// 

export async function setMaterialAlphaMode(material, alphaMode) {
    material.setAlphaMode(alphaMode);
}

export function getMaterialName(material) {
    return material.name;
}

export function getMaterialPbrMetallicRoughness(material) {
    return material.pbrMetallicRoughness ?? {};
}


//
// === PBR Metallic Roughness ===
//

export function getPbrBaseColorFactor(pbr) {
    const result = pbr.baseColorFactor;

    return result;
}

