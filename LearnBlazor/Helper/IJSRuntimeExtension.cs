using Microsoft.JSInterop;
using System.Runtime.CompilerServices;

namespace LearnBlazor.Helper
{
    public static class IJSRuntimeExtension
    {
        public static async Task ToastrSuccess(this IJSRuntime iJSRuntime, string message)
        {
            await iJSRuntime.InvokeVoidAsync("ShowToastr", "success", message);
        }


        public static async Task ToastrError(this IJSRuntime iJSRuntime, string message)
        {
            await iJSRuntime.InvokeVoidAsync("ShowToastr", "error", message);
        }

        public static async Task SweetALertSuccess(this IJSRuntime iJSRuntime, string message)
        {
            await iJSRuntime.InvokeVoidAsync("ShowSweetAlert", "success", message);
        }


        public static async Task SweetALertError(this IJSRuntime iJSRuntime, string message)
        {
            await iJSRuntime.InvokeVoidAsync("ShowSweetAlert", "error", message);
        }
    }
}
