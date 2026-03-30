using Microsoft.JSInterop;

namespace Roslan.BlazorModelViewer.Models;

public class Material(IJSObjectReference module, IJSObjectReference jsObjectRef) : ModelViewerBaseObject(module, jsObjectRef) {


    public async Task<string> GetNameAsync() {
        return await Module.InvokeAsync<string>("getMaterialName", JsObjectRef);
    }


    /// <summary>
    /// Sets the alpha mode of the material.
    /// </summary>
    /// <param name="mode">The alpha mode to set. Possible values are "OPAQUE", "MASK", and "BLEND".</param>
    /// <returns></returns>
    public async Task SetAlphaModeAsync(string mode) {
        await JsObjectRef.InvokeVoidAsync("setAlphaMode", mode);
    }

    public async Task<PbrMetallicRoughness?> GetPbrMetallicRoughnessAsync() {

        var pbrRef = await Module.InvokeAsync<IJSObjectReference?>("getMaterialPbrMetallicRoughness", JsObjectRef);
        if (pbrRef == null) return null;
        var result = new PbrMetallicRoughness(Module, pbrRef);

        return result;
    }

}
