using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Graphics;
using Android.Widget;

namespace AAD_Labwork2._2
{
	[BroadcastReceiver(Exported = true, Label = "My widget")]
	[IntentFilter(new[] { "android.appwidget.action.APPWIDGET_UPDATE" })]
	[MetaData("android.appwidget.provider", Resource = "@xml/app_widget_info")]
	public class MyWidgetProvider : AppWidgetProvider
	{
		private static readonly string ACTION_CLICK = "ACTION_CLICK";

		public override void OnUpdate(Context context, AppWidgetManager appWidgetManager, int[] appWidgetIds)
		{
			foreach (int appWidgetId in appWidgetIds)
			{
				UpdateWidget(context, appWidgetManager, appWidgetId);
			}
		}

		private void UpdateWidget(Context context, AppWidgetManager appWidgetManager, int appWidgetId)
		{
			RemoteViews views = new RemoteViews(context.PackageName, Resource.Layout.widget_layout);

			// Установка синего фона по умолчанию
			views.SetInt(Resource.Id.widget_layout, "setBackgroundColor", Color.ParseColor("#3F51B5"));

			// Обработчик нажатия
			Intent clickIntent = new Intent(context, typeof(MyWidgetProvider));
			clickIntent.SetAction(ACTION_CLICK);
			clickIntent.PutExtra(AppWidgetManager.ExtraAppwidgetId, appWidgetId);

			PendingIntent pendingIntent = PendingIntent.GetBroadcast(
				context,
				appWidgetId,
				clickIntent,
				PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable
			);

			views.SetOnClickPendingIntent(Resource.Id.widget_layout, pendingIntent);
			appWidgetManager.UpdateAppWidget(appWidgetId, views);
		}

		public override void OnReceive(Context context, Intent intent)
		{
			base.OnReceive(context, intent);

			if (ACTION_CLICK.Equals(intent.Action))
			{
				int appWidgetId = intent.GetIntExtra(AppWidgetManager.ExtraAppwidgetId, AppWidgetManager.InvalidAppwidgetId);
				if (appWidgetId != AppWidgetManager.InvalidAppwidgetId)
				{
					RemoteViews views = new RemoteViews(context.PackageName, Resource.Layout.widget_layout);

					// Случайный цвет при нажатии
					int randomColor = GetRandomColor();
					views.SetInt(Resource.Id.widget_layout, "setBackgroundColor", randomColor);

					AppWidgetManager.GetInstance(context).UpdateAppWidget(appWidgetId, views);
				}
			}
		}

		private int GetRandomColor()
		{
			var random = new System.Random();
			return Color.Rgb(
				(byte)random.Next(50, 256),
				(byte)random.Next(50, 256),
				(byte)random.Next(50, 256)
			).ToArgb();
		}
	}
}