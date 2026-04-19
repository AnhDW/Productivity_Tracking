using Newtonsoft.Json;
using System.Text;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;
using static WebApplicationBL.Client.Utility.SD;
using WebApplicationBL.Client.Utility;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace WebApplicationBL.Client.Services
{
    public class BaseService : IBaseService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenProvider _tokenProvider;

        public BaseService(IHttpClientFactory httpClientFactory, ITokenProvider tokenProvider)
        {
            _httpClientFactory = httpClientFactory;
            _tokenProvider = tokenProvider;
        }

        public async Task<ResponseDto?> SendAsync(RequestDto requestDto, bool withBearer = true)
        {
            try
            {
                HttpClient client = _httpClientFactory.CreateClient("SocialNetworkApi");

                var method = requestDto.ApiType switch
                {
                    ApiType.GET => HttpMethod.Get,
                    ApiType.POST => HttpMethod.Post,
                    ApiType.PUT => HttpMethod.Put,
                    ApiType.DELETE => HttpMethod.Delete,
                    _ => HttpMethod.Get
                };

                using HttpRequestMessage message = new(method, new Uri(requestDto.Url));

                message.Headers.Add("Accept", requestDto.ContentType == ContentType.MultipartFormData ? "*/*" : "application/json");

                if (requestDto.Data != null)
                {
                    if (requestDto.ContentType == ContentType.MultipartFormData)
                    {
                        var multipartContent = new MultipartFormDataContent();

                        foreach (var keyValue in (Dictionary<string, object>)requestDto.Data)
                        {
                            if (keyValue.Value is byte[] fileBytes)
                            {
                                var fileContent = new ByteArrayContent(fileBytes);
                                fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                                multipartContent.Add(fileContent, keyValue.Key, "uploadedfile.jpg");
                            }
                            else
                            {
                                multipartContent.Add(new StringContent(keyValue.Value.ToString()!), keyValue.Key);
                            }
                        }

                        message.Content = multipartContent;
                    }
                    else
                    {
                        message.Content = new StringContent(JsonConvert.SerializeObject(requestDto.Data), Encoding.UTF8, "application/json");
                    }
                }

                if (withBearer)
                {
                    var token = _tokenProvider.GetToken();
                    if (!string.IsNullOrEmpty(token))
                        message.Headers.Add("Authorization", $"Bearer {token}");
                }

                using HttpResponseMessage apiResponse = await client.SendAsync(message);

                var apiContent = await apiResponse.Content.ReadAsStringAsync();
                try
                {
                    var apiResponseDto = JsonConvert.DeserializeObject<ResponseDto>(apiContent);
                    if (apiResponse.Headers.TryGetValues("Pagination", out var paginationValues))
                    {
                        string paginationHeaderValue = paginationValues.FirstOrDefault() ?? string.Empty;

                        if (!string.IsNullOrEmpty(paginationHeaderValue))
                        {
                            JObject paginationObject = JObject.Parse(paginationHeaderValue);
                            apiResponseDto!.Headers = paginationObject;
                        }
                    }
                    return apiResponseDto ?? new ResponseDto { IsSuccess = false, Message = "Invalid response data" };
                }
                catch (JsonException)
                {
                    return new ResponseDto { IsSuccess = false, Message = "Response format error" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }
    }
}
