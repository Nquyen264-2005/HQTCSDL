DECLARE @FileName NVARCHAR(500);

SET @FileName = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\QLKS_Full_' 
                + REPLACE(CONVERT(VARCHAR, GETDATE(), 120), ':', '-') + '.bak';

BACKUP DATABASE QLKS
TO DISK = @FileName
WITH INIT, NAME = 'Full Backup QLKS';

