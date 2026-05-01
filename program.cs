using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

// In-memory user store
var users = new Dictionary<string, User>();

// ── ROUTES ──

app.MapGet("/", () => Results.Redirect("/index.html"));

app.MapPost("/api/register", ([FromBody] RegisterRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Phone) || string.IsNullOrWhiteSpace(req.Password))
        return Results.BadRequest(new { message = "All fields are required." });

    if (users.ContainsKey(req.Phone))
        return Results.BadRequest(new { message = "Phone number already registered." });

    users[req.Phone] = new User(req.Name, req.Phone, req.Password);
    return Results.Ok(new { message = "Account created successfully!" });
});

app.MapPost("/api/login", ([FromBody] LoginRequest req) =>
{
    if (!users.ContainsKey(req.Phone) || users[req.Phone].Password != req.Password)
        return Results.BadRequest(new { message = "Invalid phone number or password." });

    var u = users[req.Phone];
    return Results.Ok(new { name = u.Name, phone = u.Phone, balance = u.Balance });
});

app.MapPost("/api/add-money", ([FromBody] AmountRequest req) =>
{
    if (!users.ContainsKey(req.Phone))
        return Results.BadRequest(new { message = "User not found." });

    if (req.Amount <= 0)
        return Results.BadRequest(new { message = "Enter a valid amount." });

    var u = users[req.Phone];
    u.Balance += req.Amount;
    u.Transactions.Add(new Transaction("add", "➕", "Money Added", req.Amount, true));
    return Results.Ok(new { balance = u.Balance, message = $"₹{req.Amount:F2} added!" });
});

app.MapPost("/api/send-money", ([FromBody] SendRequest req) =>
{
    if (!users.ContainsKey(req.SenderPhone))
        return Results.BadRequest(new { message = "Sender not found." });

    if (!users.ContainsKey(req.RecipientPhone))
        return Results.BadRequest(new { message = "Recipient not found." });

    if (req.SenderPhone == req.RecipientPhone)
        return Results.BadRequest(new { message = "Cannot send money to yourself." });

    if (req.Amount <= 0)
        return Results.BadRequest(new { message = "Enter a valid amount." });

    var sender = users[req.SenderPhone];
    var recipient = users[req.RecipientPhone];

    if (sender.Balance < req.Amount)
        return Results.BadRequest(new { message = "Insufficient balance." });

    sender.Balance -= req.Amount;
    recipient.Balance += req.Amount;

    sender.Transactions.Add(new Transaction("send", "📤", $"Sent to {recipient.Name}", req.Amount, false));
    recipient.Transactions.Add(new Transaction("receive", "📥", $"From {sender.Name}", req.Amount, true));

    return Results.Ok(new { balance = sender.Balance, message = $"₹{req.Amount:F2} sent to {recipient.Name}!" });
});

app.MapPost("/api/pay-merchant", ([FromBody] PayRequest req) =>
{
    if (!users.ContainsKey(req.Phone))
        return Results.BadRequest(new { message = "User not found." });

    if (req.Amount <= 0)
        return Results.BadRequest(new { message = "Enter a valid amount." });

    var u = users[req.Phone];

    if (u.Balance < req.Amount)
        return Results.BadRequest(new { message = "Insufficient balance." });

    u.Balance -= req.Amount;
    u.Transactions.Add(new Transaction("pay", "🛒", $"Paid to {req.Merchant}", req.Amount, false));

    return Results.Ok(new { balance = u.Balance, message = $"Payment to {req.Merchant} successful!" });
});

app.MapGet("/api/transactions/{phone}", (string phone) =>
{
    if (!users.ContainsKey(phone))
        return Results.BadRequest(new { message = "User not found." });

    var txs = users[phone].Transactions
        .AsEnumerable()
        .Reverse()
        .Select(t => new { t.Icon, t.Emoji, t.Title, t.Amount, t.Credit, t.Time });

    return Results.Ok(txs);
});

app.Lifetime.ApplicationStarted.Register(() => {
    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("http://localhost:5000") { UseShellExecute = true });
});

app.Run();

// ── MODELS ──

class User
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Password { get; set; }
    public double Balance { get; set; } = 0;
    public List<Transaction> Transactions { get; set; } = new();

    public User(string name, string phone, string password)
    {
        Name = name; Phone = phone; Password = password;
    }
}

class Transaction
{
    public string Icon { get; set; }
    public string Emoji { get; set; }
    public string Title { get; set; }
    public double Amount { get; set; }
    public bool Credit { get; set; }
    public string Time { get; set; } = DateTime.Now.ToString("hh:mm tt");

    public Transaction(string icon, string emoji, string title, double amount, bool credit)
    {
        Icon = icon; Emoji = emoji; Title = title; Amount = amount; Credit = credit;
    }
}

// ── REQUEST MODELS ──
record RegisterRequest(string Name, string Phone, string Password);
record LoginRequest(string Phone, string Password);
record AmountRequest(string Phone, double Amount);
record SendRequest(string SenderPhone, string RecipientPhone, double Amount);
record PayRequest(string Phone, string Merchant, double Amount);