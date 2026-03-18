var builder = DistributedApplication.CreateBuilder(args);

var pg = builder.AddPostgres("dbserver")
    .WithDataVolume()
    .WithHostPort(39435)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgWeb();
var dbOutbox = pg.AddDatabase("outboxDb");
var dbInbox = pg.AddDatabase("inboxDb");

var rabbitMq = builder.AddRabbitMQ("rabbitmq");

var outbox = builder.AddProject<Projects.Outbox>("outbox")
    .WithReference(dbOutbox)
    .WaitFor(dbOutbox)
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq);

var inbox = builder.AddProject<Projects.Inbox>("inbox")
    .WithReference(dbInbox)
    .WaitFor(dbInbox)
    .WaitFor(outbox)
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq);

builder.Build().Run();
