

using Confluent.Kafka;

var config = new ProducerConfig
{
    BootstrapServers = "localhost:9092"
};

using var producer = new ProducerBuilder<string, string>(config).Build();

while (true)
{
    Console.WriteLine("Çıkmak için 'e' yazabilirsiniz!");

    Console.Write("Mesaj giriniz: ");
   
    var message = Console.ReadLine();

    if (message?.ToLower() == "e")
        break;

    var kafkaMessage = new Message<string, string> { Key = Guid.NewGuid().ToString(), Value = message };

    try
    {
        var deliveryResult = await producer.ProduceAsync("my-topic", kafkaMessage); //Burada "my-topic" kısmını kendi topic adınızla değiştiriniz.

        Console.WriteLine($"Gonderilen mesaj detayi: '{deliveryResult.Value}' Offset: '{deliveryResult.TopicPartitionOffset}'");
    }
    catch (ProduceException<string, string> e)
    {
        Console.WriteLine($"Hata alındı: {e.Error.Reason}");
    }
}