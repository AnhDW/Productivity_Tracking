namespace WebApplicationBL.Client.Models
{
    public class ResponseDto
    {
        public object? Result { get; set; }
        public object? Headers { get; set; }
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; } = "";
    }
}
