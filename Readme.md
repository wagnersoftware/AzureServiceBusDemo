# Azure Service Bus Sample (Topic + Subscriptions)

This project demonstrates a **simple Azure Service Bus setup** using:

* one **Topic**: `mytopic`
* two **Subscriptions**: `sub1` and `sub2`
* a **Producer** that sends messages
* **Consumers** that run locally and receive messages from each subscription

The goal is to provide a minimal, easy-to-understand example for local development and testing.

---

## Prerequisites

* .NET 7 or newer
* Azure account
* Azure Service Bus **Standard Tier** (required for Topics/Subscriptions)

---

## 1. Restore NuGet packages

Make sure all required NuGet packages are installed:

```bash
dotnet restore
```

Or explicitly install the Service Bus SDK:

```bash
dotnet add package Azure.Messaging.ServiceBus
```

---

## 2. Create Azure Service Bus resources

### 2.1 Create a Service Bus Namespace

1. Open the **Azure Portal**
2. Go to **Service Bus** → **Create**
3. Choose a name for the namespace (e.g. `myservicebus`)
4. Select **Pricing tier: Standard**
5. Create the namespace

---

### 2.2 Create a Topic

Inside the Service Bus namespace:

* Create a Topic named:

```text
mytopic
```

---

### 2.3 Create Subscriptions

For the topic `mytopic`, create two subscriptions:

```text
sub1
sub2
```

> No sessions or duplicate detection are required unless explicitly needed.

---

## 3. Get the Connection String

1. Open the Service Bus **Namespace**
2. Go to **Shared access policies**
3. Select `RootManageSharedAccessKey`
4. Copy the **Primary Connection String**

---

## 4. Configure the Connection String

In the Producer and Consumer code, replace the placeholder:

```csharp
string connectionString = "<YOUR_CONNECTION_STRING>";
```

with the copied connection string from the Azure Portal.

---

## 5. Run the sample

Set muliple startup projects in Visual Studio:

right-click the solution → **Set Startup Projects...** → select **Multiple startup projects** → set both Producer and Consumer projects to **Start**.

---

## Expected Behavior

* The Producer sends messages to the topic `mytopic`
* Each Subscription (`sub1`, `sub2`) receives its **own copy** of every message
* Both Consumers process the messages independently

---

## Notes

* Topics and Subscriptions must exist **before** starting the application
* Session and duplicate-detection settings cannot be changed after creation
* The same connection string can be used for Producer and Consumers for simplicity

This setup is intended for **local development and learning purposes** and can be extended with sessions, transactions, or duplicate detection as needed.
