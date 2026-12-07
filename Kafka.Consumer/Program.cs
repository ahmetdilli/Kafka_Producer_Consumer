

using Confluent.Kafka;

var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092", //Kafka'nın çalıştığı sunucunun adresini yazınız. Eğer Kafka'yı kendi bilgisayarınızda çalıştırıyorsanız localhost:9092 olarak bırakabilirsiniz.
    GroupId = "my-consumer-group",      //Kendi consumer grubunuzu oluşturabilirsiniz. Aynı gruba ait consumerlar aynı mesajları almaz, yani bir mesaj bir gruba ait sadece bir consumer tarafından alınır.
    AutoOffsetReset = AutoOffsetReset.Earliest, //Baştan okuma için Earliest, en son okuma için ise Latest kullanabilirsiniz.
    EnableAutoCommit = true //Mesajları otomatik olarak commit etmek(Yani ben okudum işaretleyebilirsin demek) için true, manuel commit etmek için ise false kullanabilirsiniz.
};

var topic = "my-topic"; //Dinlemek istediğiniz topic adını yazınız. Producer tarafında oluşturduğunuz topic adını buraya yazmalısınız.

using var consumer = new ConsumerBuilder<string, string>(config).Build();

while (true)
{
    Console.WriteLine("Mesajları tümünü dinlemek için 't' yazınız. Çıkmak için ise 'e' yazabilirsiniz!");

    var input = Console.ReadLine();

    if (input?.ToLower() == "e")
        break;

    if (input?.ToLower() == "t")
    {
        while (true)
        {
            consumer.Subscribe(topic);

            Console.WriteLine($"'{topic}' konusuna abone olundu. Mesajlar dinleniyor...");

            try
            {
                var consumeResult = consumer.Consume();

                Console.WriteLine($"Alınan mesaj: '{consumeResult.Message.Value}' Offset: '{consumeResult.TopicPartitionOffset}'");
            }
            catch (ConsumeException e)
            {
                Console.WriteLine($"Hata alındı: {e.Error.Reason}");
            }
        }
    }
}

