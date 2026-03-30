using Microsoft.JSInterop;
using Roslan.BlazorModelViewer.Extensions.Models;

namespace Roslan.BlazorModelViewer.Extensions;

public static class ModelViewerExtensions {

    extension(ModelViewer viewer) {

        public async Task<IEnumerable<Mesh>> GetMeshesFromPoint(IJSRuntime Js, double x, double y) {

            var result = await Js.InvokeAsync<IEnumerable<Mesh>>("getMeshesFromPoint", viewer, x, y);

            return null;
        }
    }
}