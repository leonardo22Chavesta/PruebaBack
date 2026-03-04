namespace Domain
{
    public class OperationResult<T>
    {
        public string? Message { get; set; }
        public bool? State { get; set; }
        public T? Data { get; set; }
    }
}
