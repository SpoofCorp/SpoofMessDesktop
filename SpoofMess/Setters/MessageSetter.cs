using CommonObjects.DTO;
using CommonObjects.Requests.Attachments;
using CommonObjects.Requests.Messages;
using SpoofMess.Models;
using SpoofMess.ViewModels.FileViewModels;
using System.Collections.ObjectModel;

namespace SpoofMess.Setters;

public static class MessageSetter
{
    extension(MessageDTO message)
    {
        public MessageModel Set() =>
        new()
        {
            Id = message.Id,
            ChatId = message.ChatId,
            SentAt = message.SendAt,
            Text = message.Text,
            User = new()
            {
                Login = message.SenderLogin,
                Name = message.SenderName,
            }
        };
    }

    extension(MessageModel message)
    {
        public CreateMessageRequest Set(List<Attachment> attachments) =>
        new()
        {
            ChatId = message.ChatId,
            Text = message.Text ?? "",
            Attachments = attachments,
        };

        public EditMessageModel GetEdit() =>
            new()
            {
                Id = message.Id,
                ChatId = message.ChatId,
                Text = message.Text ?? "",
                OldText = message.Text ?? "",
                Attachments = [.. message.Attachments],
            };
    }

    extension(EditMessageModel message)
    {
        public EditMessageRequest SetEdit(List<CommonObjects.Responses.EditAttachment> newAttachments) =>
        new()
        {
            Id = message.Id,
            ChatId = message.ChatId,
            Text = message.OldText == message.Text ? null : (message.Text ?? string.Empty),
            Attachments = newAttachments,
        };
    }

    extension(ObservableCollection<ObjectViewModel> objectViewModels)
    {
        private ObservableCollection<ObjectViewModel> GetNewObjectViewModels()
        {
            ObservableCollection<ObjectViewModel> result = [];
            foreach (ObjectViewModel objectViewModel in objectViewModels)
            {
                result.Add(objectViewModel.Clone());
            }
            return result;
        }
    }
}
