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
        /// Provides PersianDigitsModelBinder for all string model types.
        /// </summary>
        public class PersianDigitsModelBinderProvider : IModelBinderProvider
        {
            public IModelBinder? GetBinder(ModelBinderProviderContext context)
            {
                // اگر مدل از نوع string باشد، از بایندر ما استفاده شود
                if (context.Metadata.ModelType == typeof(string))
                    return new BinderTypeModelBinder(typeof(PersianDigitsModelBinder));

                return null;
            }
        }
   
}




