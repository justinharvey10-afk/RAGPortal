using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using RAGPortal.Services;

namespace RAGPortal.Components.Pages;

public partial class Home
{
    [Inject]
    public required ChatService ChatService { get; set; }

    private string userInput = string.Empty;

    private async Task SendMessage()
    {
        if (string.IsNullOrWhiteSpace(userInput))
            return;

        await ChatService.AddMessage("user", userInput);
        userInput = string.Empty;
        await InvokeAsync(StateHasChanged);
    }

    private async Task HandleKeyPress(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
        {
            await SendMessage();
        }
    }
}



