
export async function getMeshesFromPoint(viewer, x, y) {
    const symbol = Object.getOwnPropertySymbols(viewer).find((sym) => sym.description === 'scene');
    const scene = viewer?.[symbol];

    if (!scene?.camera) { // Check if scene has a camera
        return null;
    }

    const camera = scene.camera;
    const rect = viewer.getBoundingClientRect();
    const ndcX = ((x - rect.left) / rect.width) * 2 - 1;
    const ndcY = -(((y - rect.top) / rect.height) * 2 - 1);

    const mouse = new THREE.Vector2(ndcX, ndcY);
    const raycaster = new THREE.Raycaster();
    raycaster.setFromCamera(mouse, camera);

    const intersectMeshList = raycaster.intersectObjects(scene.children, true);
    if (!intersectMeshList.length) {
        return null;
    }

    return intersectMeshList;
}
