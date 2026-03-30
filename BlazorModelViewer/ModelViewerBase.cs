using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Roslan.BlazorModelViewer.Models;

namespace Roslan.BlazorModelViewer;

public class ModelViewerBase : ComponentBase {
    // TODO: Implement Disposable


    [Inject]
    protected IJSRuntime JS { get; set; }

    private IJSObjectReference? JsModelViewerInterop { get; set; }
    protected IJSObjectReference Interop => JsModelViewerInterop ?? throw new InvalidOperationException("JS interop not initialized.");

    protected ElementReference ModelViewerRef { get; set; }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="firstRender"></param>
    /// <returns></returns>
    protected override async Task OnAfterRenderAsync(bool firstRender) {
        JsModelViewerInterop = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Roslan.BlazorModelViewer/js/modelViewerInterop.js");

        await base.OnAfterRenderAsync(firstRender);
    }




    public async Task<string> GetCameraOrbitAsync() {
        return await Interop.InvokeAsync<string>("getCameraOrbit", ModelViewerRef);
    }


    /// <summary>
    ///
    /// </summary>
    /// <param name="orbit"></param>
    /// <returns></returns>
    public async Task SetCameraOrbitAsync(string orbit) {
        await Interop.InvokeVoidAsync("setCameraOrbit", ModelViewerRef, orbit);
    }



    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public async Task<string> GetCameraTargetAsync() {
        return await Interop.InvokeAsync<string>("getCameraTarget", ModelViewerRef);
    }



    /// <summary>
    ///
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public async Task SetCameraTargetAsync(string target) {
        await Interop.InvokeVoidAsync("setCameraTarget", ModelViewerRef, target);
    }



    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public async Task<string> GetFovAsync() {
        return await Interop.InvokeAsync<string>("getFov", ModelViewerRef);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="fov"></param>
    /// <returns></returns>
    public async Task SetFovAsync(string fov) {
        await Interop.InvokeVoidAsync("setFov", ModelViewerRef, fov);
    }

    public async Task SetInterpolationDecay(int decay) {
        await Interop.InvokeVoidAsync("setInterpolationDecay", ModelViewerRef, decay);
    }



    /// <summary>
    /// Returns the material at the given screen coordinates, or null if there is no material at that point.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public async Task<Material?> GetMaterialFromPointAsync(double x, double y) {

        var materialRef = await Interop.InvokeAsync<IJSObjectReference?>("getMaterialFromPoint", ModelViewerRef, x, y);
        if (materialRef == null) return null;
        var material = new Material(Interop, materialRef);

        return material;
    }

    public async Task<Material?> GetMaterialByNameAsync(string name) {
        var materialRef = await Interop.InvokeAsync<IJSObjectReference?>("getMaterialByName", ModelViewerRef, name);
        if (materialRef == null) return null;
        var material = new Material(Interop, materialRef);

        return material;
    }

    public async Task<IReadOnlyList<string>> GetAllMaterialNamesAsync() {
        var materialNames = await Interop.InvokeAsync<string[]>("getAllMaterialNames", ModelViewerRef);
        return materialNames;
    }

    public async Task<IReadOnlyList<Material>> GetAllMaterialsAsync() {
        var materialNames = await Interop.InvokeAsync<string[]>("getAllMaterialNames", ModelViewerRef);
        if (materialNames.Length == 0) return [];

        var materials = new List<Material>(materialNames.Length);
        foreach (var materialName in materialNames) {
            var material = await GetMaterialByNameAsync(materialName);
            if (material != null) {
                materials.Add(material);
            }
        }

        return materials;
    }
}