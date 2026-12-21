using s00pro.Core.Domain.Entities.Mail;

namespace s00pro.Core.Domain.Models.Folders;

public record SystemFolderConfiguration(MailItemFolder SentFolder,
                                        MailItemFolder DraftFolder,
                                        MailItemFolder ArchiveFolder,
                                        MailItemFolder TrashFolder,
                                        MailItemFolder JunkFolder);
