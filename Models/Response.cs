namespace crud.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; } = "Invalid";
        public object? Data { get; set; } = null;
    }
}
