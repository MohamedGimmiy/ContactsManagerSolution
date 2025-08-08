using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{
    public class ResponseHeaderFilterFactoryAttribute : Attribute, IFilterFactory
    {
        public bool IsReusable => false;
        private string? Key { get; set; }
        private string? Value { get; set; }
        private int Order { get; set; }

        public ResponseHeaderFilterFactoryAttribute(string? key, string? value, int order)
        {
            Key = key;
            Value = value;
            Order = order;
        }

        public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
        {
            var filter =  new ResponseHeaderActionFilter(Key,Value,Order);
            return filter;
        }
    }
    public class ResponseHeaderActionFilter : IAsyncActionFilter, IOrderedFilter
    {
        private readonly string _key;
        private readonly string _value;
        public  int Order { get; }

        public ResponseHeaderActionFilter(
            string key, string value, int order)
        {
            _key = key;
            _value = value;
            Order = order;
        }


        //public void OnActionExecuted(ActionExecutedContext context)
        //{
        //    _logger.LogInformation("{FilterName}.{MethodName}", nameof(ResponseHeaderActionFilter),
        //        nameof(OnActionExecuted));

        //    context.HttpContext.Response.Headers[_key] = _value;
        //}

        //public void OnActionExecuting(ActionExecutingContext context)
        //{
        //    _logger.LogInformation("{FilterName}.{MethodName}", nameof(ResponseHeaderActionFilter),
        //        nameof(OnActionExecuting));
        //}

        public  async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            await next();


            context.HttpContext.Response.Headers[_key] = _value;
        }
    }
}
