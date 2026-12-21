using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Mail;

namespace s00pro.Core.Domain.Interfaces;

public interface IEmailTemplateService
{
    Task<List<EmailTemplate>> GetEmailTemplatesAsync();
    Task<EmailTemplate> GetEmailTemplateAsync(Guid templateId);
    Task<EmailTemplate> CreateEmailTemplateAsync(EmailTemplate template);
    Task<EmailTemplate> UpdateEmailTemplateAsync(EmailTemplate template);
    Task<EmailTemplate> DeleteEmailTemplateAsync(EmailTemplate template);
}
