namespace MyLab.ElegantWebAPI.ApiGateway.Constants
{
    /// <summary>
    /// Status values returned in the <c>status</c> field of an API response.
    /// </summary>
    public static class ApiResponseStatus
    {
        /// <summary>
        /// An unhandled exception occurred while processing the request.
        /// </summary>
        public const string UnexpectedException = "UnexpectedException";

        /// <summary>
        /// The request failed model validation.
        /// </summary>
        public const string InvalidModel = "InvalidModel";
    }
}
