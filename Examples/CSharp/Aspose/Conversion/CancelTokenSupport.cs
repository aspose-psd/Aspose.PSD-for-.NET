using System;
using System.IO;
using Aspose.PSD.FileFormats.Psd;
using Aspose.PSD.FileFormats.Psd.Layers.FillSettings;
using Aspose.PSD.FileFormats.Psd.Layers.LayerEffects;
using Aspose.PSD.ImageLoadOptions;
using Aspose.PSD.FileFormats.Core.Blending;
using Aspose.PSD.FileFormats.Psd.Layers.Gradient;
using Aspose.PSD.FileFormats.Psd.Core.RawColor;
using Aspose.PSD.ImageOptions;
using Aspose.PSD.FileFormats.Png;
using Aspose.PSD.CoreExceptions;
using System.Text;

namespace Aspose.PSD.Examples.Aspose.DrawingImages
{
    class CancelTokenSupport
    {
        public static void Run_LoadExample()
        {
            // The path to the documents directory.
            string baseDir = RunExamples.GetDataDir_PSD();
            string outputDir = RunExamples.GetDataDir_Output();

            //ExStart:CancelTokenSupport
            //ExSummary:The following code demonstrates the support how to use CancelToken on file loading.

            // Please note, using of Thread in this test is not good solution.
            // Thread is used for our internal pipelines. You can use any other implementation.
            string sourceZip = Path.Combine(baseDir, "PRUEBA_PSB_COMPRESSED.zip");

            System.IO.Compression.ZipFile.ExtractToDirectory(sourceZip, outputDir, true);

            string sourceFile = Path.Combine(outputDir, "PRUEBA_PSB_COMPRESSED.psb");

            var loadLog = new StringBuilder();
            var loadToken = new CancelToken();
            var loadOpt = new PsdLoadOptions() { CancelToken = loadToken };

            var loadStarted = new ManualResetEvent(false);
            var loadCanceled = new ManualResetEvent(false);
            var loadExceptionObtainedOrLoadingComplete = new ManualResetEvent(false);

            PsdImage loadedImage = null;
            bool loadCancelRequestedExceptionThrown = false;
            string errorMessage = string.Empty;

            // Thread 1: Opens the file
            var loadThread = new Thread(new ThreadStart(() =>
            {
                try
                {
                    loadStarted.Set();
                    loadLog.AppendLine("Starting load...");

                    using (loadedImage = (PsdImage)Image.Load(sourceFile, loadOpt))
                    {
                        loadCancelRequestedExceptionThrown = false;
                        loadLog.AppendLine("Loading is complete");
                    }
                    loadExceptionObtainedOrLoadingComplete.Set();
                }
                catch (Exception e)
                {
                    loadCancelRequestedExceptionThrown = true;
                    loadLog.AppendLine("Loading exception thrown");
                    loadExceptionObtainedOrLoadingComplete.Set();

                    var ex = FindCancelRequestedException(e);
                    if (ex == null)
                    {
                        errorMessage = "Test failed not with Cancel Exception";
                    }

                    if (!ex.Message.Contains("Loading"))
                    {
                        errorMessage = "Test with Cancel request Exception, but with the incorrect message";
                    }
                }
            }));

            // Thread 2: Cancels the opening
            var cancelLoadThread = new Thread(new ThreadStart(() =>
            {
                loadStarted.WaitOne();
                loadLog.AppendLine("Cancelling load...");
                loadToken.Cancel();
                loadLog.AppendLine("Loading has been canceled");
                loadCanceled.Set();
            }));


            cancelLoadThread.Start();
            loadThread.Start();

            loadCanceled.WaitOne();
            loadExceptionObtainedOrLoadingComplete.WaitOne();
            Console.WriteLine(loadLog.ToString());

            if (!loadCancelRequestedExceptionThrown)
            {
                throw new Exception("Loading of file was completed, but should be thrown CancelRequestedException");
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // These files are not needed. The input zip-archive stays
            File.Delete(sourceFile);

            //ExEnd:CancelTokenSupport

            Console.WriteLine("CancelTokenSupport executed successfully");
        }

        public static void Run_SaveExample()
        {
            // The path to the documents directory.
            string baseDir = RunExamples.GetDataDir_PSD();
            string outputDir = RunExamples.GetDataDir_Output();

            //ExStart:CancelTokenSupport
            //ExSummary:The following code demonstrates the support how to use CancelToken on exporting file.

			// Please note, using of Thread in this test is not good solution.
			// Thread is used for our internal pipelines. You can use any other implementation.
            string sourceZip = Path.Combine(baseDir, "PRUEBA_PSB_COMPRESSED.zip");

            System.IO.Compression.ZipFile.ExtractToDirectory(sourceZip, outputDir, true);

            string sourceFile = Path.Combine(outputDir, "PRUEBA_PSB_COMPRESSED.psb");
			string outputFile = Path.Combine(outputDir, "out_PRUEBA_PSB_COMPRESSED.psb");

			// Testing of Cancellation on Saving of PSD
			var saveLog = new StringBuilder();
			var saveToken = new CancelToken();
			bool saveCancelRequestedExceptionThrown = false;

			var saveStarted = new ManualResetEvent(false);
			var saveCanceled = new ManualResetEvent(false);
			var fileClosed = new ManualResetEvent(false);
			var saveExceptionObtainedOrSavingComplete = new ManualResetEvent(false);
			string errorMessage = string.Empty;

			// Thread 1: Saves the file 
			var saveThread = new Thread(new ThreadStart(() =>
			{
				using (var loadedImage = (PsdImage)Image.Load(sourceFile))
				{
					try
					{
						saveLog.AppendLine("Starting saving");
						saveStarted.Set();
						loadedImage.Save(outputFile, new PsdOptions() { PsdVersion = PsdVersion.Psb, CancelToken = saveToken });
						saveLog.AppendLine("Saving completed");
						saveCancelRequestedExceptionThrown = false;
						saveExceptionObtainedOrSavingComplete.Set();
					}
					catch (Exception e)
					{
						saveCancelRequestedExceptionThrown = true;
						saveLog.AppendLine("Saving exception thrown");
						saveExceptionObtainedOrSavingComplete.Set();

						var ex = FindCancelRequestedException(e);
						if (ex == null)
						{
							errorMessage = "Test failed not with Cancel Exception";
							return;
						}

						if (!ex.Message.Contains("Saving/Export"))
						{
							errorMessage = "Test with Cancel request Exception, but with the incorrect message";
							return;
						}
					}
				}

				fileClosed.Set();
			}));

			// Thread 2: Cancels the saving
			var cancelSaveThread = new Thread(new ThreadStart(() =>
			{
				saveStarted.WaitOne();

				// Saving takes a long time, so we can add sleep
				Thread.Sleep(1000);
				saveLog.AppendLine("Cancelling save...");
				saveToken.Cancel();
				saveLog.AppendLine("Saving cancelled");
				saveCanceled.Set();

			}));
			cancelSaveThread.Start();
			saveThread.Start();

			saveCanceled.WaitOne();
			saveExceptionObtainedOrSavingComplete.WaitOne();

			Console.WriteLine(saveLog.ToString());
			if (!saveCancelRequestedExceptionThrown)
			{
				throw new Exception("Saving of file was completed, but should be thrown CancelRequestedException");
			}

			if (!string.IsNullOrEmpty(errorMessage))
			{
				throw new Exception(errorMessage);
			}

			fileClosed.WaitOne();
			// These files are not needed. The input zip-archive stays
			File.Delete(outputFile);
			File.Delete(sourceFile);

            //ExEnd:CancelTokenSupport

            Console.WriteLine("CancelTokenSupport executed successfully");
        }


		private static CancelRequestedException FindCancelRequestedException(Exception ex)
		{
			while (ex != null)
			{
				var cre = ex as CancelRequestedException;
				if (cre != null)
				{
					return cre;
				}

				ex = ex.InnerException;
			}
			return null;
		}
    }
}
