using Aquality.Selenium.Browsers;
using System.Net;
using TestYandexApi.Framework.Tests;
using TestYandexApi.Framework.Utils;
using TestYandexApi.YandexDriveTests.Models.TestModels;
using TestYandexApi.YandexDriveTests.Pages;
using TestYandexApi.YandexDriveTests.Services;
using TestYandexApi.YandexDriveTests.Steps;
using TestYandexApi.YandexDriveTests.Utils;

namespace TestYandexApi.YandexDriveTests.Tests
{
    public class TestYandexDrive : BaseTest
    {
        [Test]
        public async Task YandexDriveTest()
        {
            AqualityServices.Logger.Info($"Шаг 1: Переходим на главную страницу диска.");
            var driveMainPage = new DriverMainPage();
            Assert.That(driveMainPage.State.WaitForDisplayed(), $"{driveMainPage.Name} не отображается");

            AqualityServices.Logger.Info($"Шаг 2: Авторизуемся под тестовым пользователем, проверяем, что вошли в аккаунт.");
            driveMainPage.GoToLoginPage();
            var loginPage = new LoginPage();
            Assert.That(loginPage.State.WaitForDisplayed(), $"{loginPage.Name} не отображается");
            var loginSteps = new LoginSteps();
            loginSteps.LoginUserForm(EnvProvider.User);
            var diskPage = new DiskPage();
            Assert.That(diskPage.State.WaitForDisplayed(), $"{diskPage.Name} не отображается");

            AqualityServices.Logger.Info($"Шаг 3: Добавляем текстовый файл через API, проверяем код в ответе.");
            var yandexDriverService = new YandexDriveService(EnvProvider.YandexToken);
            var file = new TextFile
            {
                Title = $"{RandomDataGenerator.RandomString(Configuration.ProjectConfig.Generation.TitleMinLength, 
                Configuration.ProjectConfig.Generation.TitleMaxLength)}{TestDataProvider.TestData.StartExtension}",
                Body = RandomDataGenerator.RandomString(Configuration.ProjectConfig.Generation.BodyMinLength, 
                Configuration.ProjectConfig.Generation.BodyMaxLength)
            };
            var remotePath = $"{Configuration.ProjectConfig.UploadFolder}{file.Title}";
            var uploadResponse = yandexDriverService.UploadTextFileAsync(remotePath, file.Body).GetAwaiter().GetResult();
            Assert.That(uploadResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Файл не загружен");

            AqualityServices.Logger.Info($"Шаг 4: Проверяем, что файл появился на диске и его имя соотвествует отправленному.");
            Assert.That(diskPage.IsFileDisplayed(file.Title), Is.True, $"Файл {file.Title} не отображается на диске");
            Assert.That(diskPage.GetFileName(file.Title), Is.EqualTo(file.Title), "Имя файла на странице не соотвествует локальнмоу");

            AqualityServices.Logger.Info($"Шаг 5: Открываем документ в новой вкладке, проверяем его содержимое, закрываем вкладку.");
            diskPage.OpenFile(file.Title);
            var textFilePage = new TextFilePage();
            AqualityServices.Browser.Tabs().SwitchToLast();
            Assert.That(textFilePage.State.WaitForDisplayed(), $"{textFilePage.Name} не отображается");
            Assert.That(file.Body, Is.EqualTo(textFilePage.GetPageText()), "Содержимое файла на диске и локального файла различно");
            AqualityServices.Browser.Tabs().Close();
            AqualityServices.Browser.Tabs().SwitchToLast();

            AqualityServices.Logger.Info($"Шаг 6: Меняем расширением файла, проверяем ответный статус-код.");
            Assert.That(diskPage.State.WaitForDisplayed(), $"{diskPage.Name} не отображается");
            var oldPath = remotePath;
            var newPath = Path.ChangeExtension(oldPath, TestDataProvider.TestData.TargetExtension);
            file.Title = Path.ChangeExtension(file.Title, TestDataProvider.TestData.TargetExtension);
            var renameResponse = yandexDriverService.RenameFileAsync(oldPath, newPath).GetAwaiter().GetResult();
            Assert.That(renameResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Не удалось переименовать файл");

            AqualityServices.Logger.Info($"Шаг 7: Проверяем, что расширение файла изменилось.");
            Assert.That(diskPage.IsFileDisplayed(file.Title), Is.True, $"Файл {file.Title} не отображается на диске");

            AqualityServices.Logger.Info($"Шаг 8: Загружаем файл с тем же именем, что и в предыдущем шаге, проверяем статус-код.");
            var imagePath = TestDataProvider.TestImagePath;
            var imageBytes = File.ReadAllBytes(imagePath);
            var uploadImageResponse = yandexDriverService.UploadImageFileAsync(newPath, imageBytes).GetAwaiter().GetResult();
            Assert.That(uploadImageResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Изображение не загружено");
            AqualityServices.Browser.Driver.Navigate().Refresh();

            AqualityServices.Logger.Info($"Шаг 9: Открываем изображение, проверяем, что оно соотвествует загруженному в предыдущем шаге.");
            diskPage.OpenFile(file.Title);
            var downloadedImageBytes = yandexDriverService.DownloadFileAsBytesAsync(newPath).GetAwaiter().GetResult();
            Assert.That(HashHelper.ComputeSha256(imageBytes), Is.EqualTo(HashHelper.ComputeSha256(downloadedImageBytes)), "Картинки не соотвествуют друг другу");
            diskPage.ClickCloseImageButton();

            AqualityServices.Logger.Info($"Шаг 10: Перетаскиваем файл в корзину.");
            diskPage.DragFileToTrash(file.Title);
            diskPage.ClickConfirmDeleteButton();

            AqualityServices.Logger.Info($"Шаг 11: Проверяем, что файл в корзине.");
            var isInTrash = yandexDriverService.WaitUntilFileInTrash(file.Title);
            Assert.That(isInTrash, Is.True, $"Файл {file.Title} не был перемещен в корзину.");

            AqualityServices.Logger.Info($"Шаг 12: Восстанавливем файл из корзины.");
            var restoreResponse = yandexDriverService.RestoreFileByNameAsync(file.Title).GetAwaiter().GetResult();
            Assert.That(restoreResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Файл не восстановлен из корзины");

            AqualityServices.Logger.Info($"Шаг 13: Проверяем, что файл вновь появился на диске.");
            Assert.That(diskPage.IsFileDisplayed(file.Title), Is.True, $"Файл {file.Title} не появился в интерфейсе после восстановления");

            AqualityServices.Logger.Info($"Шаг 14: Удаляем файл безвозвратно.");
            var deleteResponse = yandexDriverService.PermanentlyDeleteFileAsync(newPath).GetAwaiter().GetResult();
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), $"Файл не удален безвозвратно. Получен статус: {deleteResponse.StatusCode}");

            AqualityServices.Logger.Info($"Шаг 15: Проверяем, что файл удален безвозвратно.");
            var isGone = diskPage.IsFileDisplayed(file.Title);
            Assert.That(isGone, Is.True, $"Файл {file.Title} всё еще отображается в UI после удаления");
        }
    }
}
