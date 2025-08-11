using Microsoft.AspNetCore.Mvc.ModelBinding;
using Phoenix.Data.Repositories;
using System.Reflection;

public class PersianDigitsModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var val = bindingContext.ValueProvider
                    .GetValue(bindingContext.ModelName)
                    .FirstValue;
        if (val != null)
        {
            val = val
                .Replace('۰', '0').Replace('۱', '1') /* … سایر ارقام فارسی */
                .Replace('۹', '9');
        }
        bindingContext.Result = ModelBindingResult.Success(val);
        return Task.CompletedTask;
    }
}
