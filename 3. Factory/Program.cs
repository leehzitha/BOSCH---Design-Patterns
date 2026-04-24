var factory = new Factory();

factory.AddFunc("windows", () => new Windows());
factory.AddFunc("linux", () => new Linux());
factory.AddFunc("mac", () => new Mac());

var application = new Application("linux", factory);
application.Create();

