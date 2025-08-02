# Azure AI C# Sample Projects

This repository contains two C# console applications that demonstrate how to use Azure OpenAI services with the Azure SDK and Microsoft.Extensions.AI abstractions.

## Prerequisites

- .NET 9.0 SDK or later
- An Azure subscription with access to Azure OpenAI
- Azure Open AI resource
- The following user secrets set for each project:
  - `AZURE_OPENAI_ENDPOINT`: Your Azure OpenAI endpoint URL
  - `AZURE_OPENAI_GPT_NAME`: The deployment name of your GPT model

## Simple chat

An interactive chat application that uses Azure OpenAI's GPT model. It demonstrates:

- Authenticating with Azure OpenAI using `DefaultAzureCredential` and user secrets.
- Setting up a chat client and maintaining chat history.
- Streaming responses from the AI model in real time.
- Using a system prompt to guide the assistant's behavior (e.g., as a travel and culture expert).

## Summarize a file content

A sample that shows how to use Azure OpenAI to summarize the contents of a local file.

- Reads a file from disk (update the `filePath` variable as needed).
- Sends the file content as a prompt to the Azure OpenAI chat client.
- Streams and prints the summary response from the AI model.
