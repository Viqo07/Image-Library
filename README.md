\# ImageLibrary – File Uploads \& Security



\## Project Description

ImageLibrary is an ASP.NET Core Razor Pages application that allows users to upload images and view them in a gallery.



\## Features

\- Upload JPG and PNG images.

\- Validate image file types.

\- Reject images that are 2 MB or larger.

\- Require an image title.

\- Save uploaded images in `wwwroot/uploads/`.

\- Store image filenames and titles in `data/images.json`.

\- Display uploaded images and titles in the gallery.

\- Use anti-forgery token protection on the upload form.



\## Technologies Used

\- C#

\- ASP.NET Core Razor Pages

\- HTML

\- Bootstrap

\- JSON

\- JavaScript



\## How to Run

1\. Open PowerShell.

2\. Navigate to the project folder.

3\. Run `dotnet run`.

4\. Open the application in your browser.

5\. Visit `/Upload` to upload an image.

6\. Visit `/Gallery` to view uploaded images.



\## Screenshots



\### Upload Page

!\[Upload Page](Upload.png)



\### Image Gallery

!\[Image Gallery](Gallery.png)

