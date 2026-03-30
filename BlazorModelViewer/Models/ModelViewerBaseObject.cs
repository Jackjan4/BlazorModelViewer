using Microsoft.JSInterop;

namespace Roslan.BlazorModelViewer.Models;

public abstract class ModelViewerBaseObject(IJSObjectReference module, IJSObjectReference jsObjectRef) {

    protected IJSObjectReference Module { get; init; } = module;
    protected IJSObjectReference JsObjectRef { get; init; } = jsObjectRef;

}
