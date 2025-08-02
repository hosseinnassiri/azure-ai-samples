# Azure AI C# Sample Projects

This repository contains two C# console applications that demonstrate how to use Azure OpenAI services with the Azure SDK and Microsoft.Extensions.AI abstractions.

---

## Table of Contents

- [Prerequisites](#prerequisites)
- [Setup and Configuration](#setup-and-configuration)
- [Running the Samples](#running-the-samples)
- [Project Descriptions](#project-descriptions)
  - [Simple Chat](#simple-chat)
  - [Summarize a File Content](#summarize-a-file-content)

---

## Prerequisites

- [.NET 9.0 SDK or later](https://dotnet.microsoft.com/download)
- [Azure CLI](https://docs.microsoft.com/cli/azure/install-azure-cli)
- An Azure subscription with access to Azure OpenAI
- Azure OpenAI resource
- The following user secrets set for each project:
  - `AZURE_OPENAI_ENDPOINT`: Your Azure OpenAI endpoint URL
  - `AZURE_OPENAI_GPT_NAME`: The deployment name of your GPT model

## Setup and Configuration

### 1. Create and Configure Azure OpenAI Resources

Replace values in angle brackets (`<...>`) with your own.

```powershell
# Set your subscription
az account set --subscription <subscription-id>

# Create a resource group
az group create --name <resourcegroup-name> --location <location>

# Assign Cognitive Services OpenAI User role
az role assignment create --role "5e0bd9bd-7b93-4f28-af87-19fc36ad61bd" `
  --assignee-object-id <principal-id> `
  --scope /subscriptions/<subscription-id>/resourceGroups/<resourcegroup-name> `
  --assignee-principal-type User

# Create Azure OpenAI resource
az cognitiveservices account create `
  --name <oai-resource-name> `
  --resource-group <resourcegroup-name> `
  --location <location> `
  --kind OpenAI `
  --sku s0 `
  --subscription <subscription-id> `
  --custom-domain <oai-resource-name> `
  --yes

# Get the endpoint URL
az cognitiveservices account show `
  --name <oai-resource-name> `
  --resource-group <resourcegroup-name> `
  | jq -r .properties.endpoint

# Deploy a model
az cognitiveservices account deployment create `
  --name <oai-resource-name> `
  --resource-group <resourcegroup-name> `
  --deployment-name MyModel `
  --model-name gpt-4o `
  --model-version "2024-11-20" `
  --model-format OpenAI `
  --sku-capacity "1" `
  --sku-name "Standard"
```

- For more details on how to create azure open ai resource, see the [Create and deploy an Azure OpenAI in Azure AI Foundry Models](https://learn.microsoft.com/en-us/azure/ai-foundry/openai/how-to/create-resource?pivots=cli).

- For more details on authentication and authorization, see the [Azure AI Services Authentication Guide](https://learn.microsoft.com/en-us/dotnet/ai/azure-ai-services-authentication).

### 2. Set User Secrets

In each project folder, run:

```powershell
dotnet user-secrets set AZURE_OPENAI_ENDPOINT "<your-endpoint-url>"
dotnet user-secrets set AZURE_OPENAI_GPT_NAME "<your-gpt-deployment-name>"
```

## Running the Samples

Navigate to the desired project folder and run:

```powershell
dotnet build
dotnet run
```

## Project Descriptions

### Simple Chat

An interactive chat application that uses Azure OpenAI's GPT model. It demonstrates:

- Authenticating with Azure OpenAI using `DefaultAzureCredential` and user secrets.
- Setting up a chat client and maintaining chat history.
- Streaming responses from the AI model in real time.
- Using a system prompt to guide the assistant's behavior (e.g., as a travel and culture expert).

### Summarize a File Content

A sample that shows how to use Azure OpenAI to summarize the contents of a local file.

- Reads a file from disk (update the `filePath` variable as needed).
- Sends the file content as a prompt to the Azure OpenAI chat client.
- Streams and prints the summary response from the AI model.
