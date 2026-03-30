using System.Drawing;
using Microsoft.JSInterop;

namespace Roslan.BlazorModelViewer.Models;

public class PbrMetallicRoughness(IJSObjectReference module, IJSObjectReference jsObjectRef) : ModelViewerBaseObject(module, jsObjectRef) {



    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<Color> GetBaseColorFactorAsync() {
        var jsColor = await Module.InvokeAsync<double[]>("getPbrBaseColorFactor", JsObjectRef);

        var color = Color.FromArgb((int)(jsColor[3] * 255), (int)(jsColor[0] * 255), (int)(jsColor[1] * 255), (int)(jsColor[2] * 255));

        return color;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task SetBaseColorFactorAsync(string color) {
        await JsObjectRef.InvokeVoidAsync("setBaseColorFactor", color);
    }


    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task SetBaseColorFactorAsync(double[] color) {

        if (color.Length != 3 && color.Length != 4) {
            throw new ArgumentException("Color array must have either 3 (RGB) or 4 (RGBA) elements.");
        }

        await JsObjectRef.InvokeVoidAsync("setBaseColorFactor", color);
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="r"></param>
    /// <param name="g"></param>
    /// <param name="b"></param>
    /// <param name="a"></param>
    /// <returns></returns>
    public async Task SetBaseColorFactorAsync(double r, double g, double b, double? a = null) {
        double[] color;

        if (a.HasValue) color = [r, g, b, a.Value];
        else color = [r, g, b];

        await SetBaseColorFactorAsync(color);
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="color"></param>
    /// <returns></returns>
    public async Task SetBaseColorFactorAsync(Color color) {

        // Convert the Color to an array of doubles in the range [0, 1]
        var r = color.R / 255.0;
        var g = color.G / 255.0;
        var b = color.B / 255.0;
        var a = color.A / 255.0;

        double[] arrColor = [r, g, b, a];
        await SetBaseColorFactorAsync(arrColor);
    }
}