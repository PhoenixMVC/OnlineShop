using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Phoenix.Common.Utilities
{
    /// <summary>
    /// A simple model binder that converts Persian and Arabic‑Indic digits
    /// in any string input to English digits.
    /// </summary>
    public class PersianDigitsModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            // دریافت مقدار خام از ورودی
            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var rawValue = valueProviderResult.FirstValue;
            if (rawValue is null)
            {
                // اگر مقداری وجود نداشت، نتیجه null باشد
                bindingContext.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            // تبدیل ارقام فارسی/عربی به انگلیسی
            var normalized = rawValue
                .Replace('۰', '0').Replace('۱', '1').Replace('۲', '2')
                .Replace('۳', '3').Replace('۴', '4').Replace('۵', '5')
                .Replace('۶', '6').Replace('۷', '7').Replace('۸', '8')
                .Replace('۹', '9')
                .Replace('٠', '0').Replace('١', '1').Replace('٢', '2')
                .Replace('٣', '3').Replace('٤', '4').Replace('٥', '5')
                .Replace('٦', '6').Replace('٧', '7').Replace('٨', '8')
                .Replace('٩', '9');

            bindingContext.Result = ModelBindingResult.Success(normalized);
            return Task.CompletedTask;
        }
    }
}




