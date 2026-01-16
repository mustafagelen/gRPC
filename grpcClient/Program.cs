using Grpc.Net.Client;
using grpcMessageClient;

var channel = GrpcChannel.ForAddress("http://localhost:5245");
var messageClient = new Message.MessageClient(channel);


CancellationTokenSource cancellation = new CancellationTokenSource();
var request = messageClient.SendMessage();
var task1 = Task.Run(async () =>
{
    for (int i = 0; i < 10; i++)
    {
        await Task.Delay(1000);
        await request.RequestStream.WriteAsync(new MessageRequest
        {
            Message = $"Gönderilen Mesaj {i + 1}",
            Name = "Mustafa"
        });
    }
});

while (await request.ResponseStream.MoveNext(cancellation.Token))
{
    var response = request.ResponseStream.Current;
    Console.WriteLine($"Gelen Mesaj: {response.Message}");
}
await task1;
await request.RequestStream.CompleteAsync();
