using System;

using System.Collections.Generic;

using System.IO;

using GTA;

using GTA.Math;

using GTA.Native;

public class Speeders1803 : Script

{

private class AIVehicle

{

public Vehicle Vehicle;

public Ped Driver;

public bool HasReactedToLights;

public AIVehicle(Vehicle vehicle, Ped driver)

{

Vehicle = vehicle;

Driver = driver;

HasReactedToLights = false;

}

}

private class SpawnPoint

{

public Vector3 Position;

public float Heading;

public SpawnPoint(Vector3 position, float heading)

{

Position = position;

Heading = heading;

}

}

private readonly List<AIVehicle> spawnedAI = new List<AIVehicle>();

private DateTime lastSpawnTime = DateTime.MinValue;

private static readonly Random random = new Random();

private bool playerLightsActive;

private bool previousLightsState;

private List<string> vehicleModels = new List<string>();

private float minDistance = 300f;

private float maxDistance = 900f;

private int spawnIntervalSeconds = 10;

private bool showSpawnNotifications = false;

private float emergencyReactionDistance = 150f;

private readonly List<string> pedModels = new List<string>

{

"business01afm", "business01amf", "business01amm", "business01afy", "business02afm", "business02amf", "business02afy", "business03afm", "business03amf", "business03afy",

"business04afm", "business04amf", "business04afy", "a_m_m_afriamer_01", "a_m_m_beach_01", "a_m_m_beach_02", "a_m_m_bevhills_01", "a_m_m_bevhills_02", "a_m_m_business_01", "a_m_m_eastsa_01",

"a_m_m_eastsa_02", "a_m_m_farmer_01", "a_m_m_fatlatin_01", "a_m_m_genfat_01", "a_m_m_genfat_02", "a_m_m_golfer_01", "a_m_m_hasjew_01", "a_m_m_hillbilly_01", "a_m_m_ktown_01", "a_m_m_ktown_02",

"a_m_m_malibu_01", "a_m_m_mexcntry_01", "a_m_m_mexlabor_01", "a_m_m_mexthug_01", "a_m_m_og_boss_01", "a_m_m_paparazzi_01", "a_m_m_polynesian_01", "a_m_m_prolhost_01", "a_m_m_rurmeth_01", "a_m_m_salton_01",

"a_m_m_salton_02", "a_m_m_salton_03", "a_m_m_salton_04", "a_m_m_skater_01", "a_m_m_skidrow_01", "a_m_m_soclate_01", "a_m_m_soucent_01", "a_m_m_soucent_02", "a_m_m_soucent_03", "a_m_m_soucent_04",

"a_m_m_stlat_01", "a_m_m_tennis_01", "a_m_m_tourist_01", "a_m_m_tramp_01", "a_m_m_trampbeac_01", "a_m_m_tranvest_01", "a_m_m_tranvest_02", "a_m_m_worker_01", "a_f_m_beach_01", "a_f_m_bevhills_01",

"a_f_m_bevhills_02", "a_f_m_bodybuild_01", "a_f_m_business_01", "a_f_m_business_02", "a_f_m_downtown_01", "a_f_m_eastsa_01", "a_f_m_eastsa_02", "a_f_m_fatbla_01", "a_f_m_fatcult_01", "a_f_m_fatwhite_01",

"a_f_m_ktown_01", "a_f_m_ktown_02", "a_f_m_prolhost_01", "a_f_m_salton_01", "a_f_m_skidrow_01", "a_f_m_soucent_01", "a_f_m_soucent_02", "a_f_m_soucent_03", "a_f_m_tennis_01", "a_f_m_tourist_01",

"a_f_m_tramp_01", "a_f_m_trampbeac_01", "a_f_o_genstreet_01", "a_f_o_indian_01", "a_f_o_ktown_01", "a_f_o_salton_01", "a_f_o_soucent_01", "a_f_o_soucent_02", "a_f_y_beach_01", "a_f_y_bevhills_01",

"a_f_y_bevhills_02", "a_f_y_bevhills_03", "a_f_y_bevhills_04", "a_f_y_business_01", "a_f_y_business_02", "a_f_y_business_03", "a_f_y_business_04", "a_f_y_eastsa_01", "a_f_y_eastsa_02", "a_f_y_eastsa_03",

"a_f_y_epsilon_01", "a_f_y_fitness_01", "a_f_y_fitness_02", "a_f_y_golfer_01", "a_f_y_hiker_01", "a_f_y_hipster_01", "a_f_y_hipster_02", "a_f_y_hipster_03", "a_f_y_hipster_04", "a_f_y_indian_01",

"a_f_y_juggalo_01", "a_f_y_runner_01", "a_f_y_rurmeth_01", "a_f_y_soucent_01", "a_f_y_soucent_02", "a_f_y_soucent_03", "a_f_y_tennis_01", "a_f_y_tourist_01", "a_f_y_tourist_02", "a_f_y_vinewood_01",

"a_f_y_vinewood_02", "a_f_y_vinewood_03", "a_f_y_vinewood_04", "a_f_y_yoga_01", "g_m_y_ballaeast_01", "g_m_y_ballaorig_01", "g_m_y_ballasout_01", "g_m_y_famca_01", "g_m_y_famdnf_01", "g_m_y_famfor_01",

"g_m_y_korean_01", "g_m_y_korean_02", "g_m_y_korlieut_01", "g_m_y_lost_01", "g_m_y_lost_02", "g_m_y_lost_03", "g_m_y_mexgang_01", "g_m_y_mexgoon_01", "g_m_y_mexgoon_02", "g_m_y_mexgoon_03",

"g_m_y_pologoon_01", "g_m_y_pologoon_02", "g_m_y_salvaboss_01", "g_m_y_salvagoon_01", "g_m_y_salvagoon_02", "g_m_y_salvagoon_03", "g_m_y_strpunk_01", "g_m_y_strpunk_02"

};

private readonly SpawnPoint[] spawnPoints = new SpawnPoint[28]

{

new SpawnPoint(new Vector3(699.51f, -186.7f, 46.5f), 338.18f),

new SpawnPoint(new Vector3(1300.75f, 573.51f, 79.92f), 322.24f),

new SpawnPoint(new Vector3(1732.05f, 1569.41f, 84.16f), 347.38f),

new SpawnPoint(new Vector3(1098.81f, -1780.63f, 28.81f), 206.8f),

new SpawnPoint(new Vector3(865.21f, -670.09f, 42.74f), 58.99f),

new SpawnPoint(new Vector3(-59.44f, -484.27f, 31.7f), 94.77f),

new SpawnPoint(new Vector3(-310.73f, -538.73f, 24.86f), 279.1f),

new SpawnPoint(new Vector3(-407.7f, -1506.49f, 37.01f), 353.14f),

new SpawnPoint(new Vector3(-1613.2f, -756.05f, 11.15f), 248.35f),

new SpawnPoint(new Vector3(1815.76f, 2193.65f, 53.6f), 170.97f),

new SpawnPoint(new Vector3(2088.07f, 1382.91f, 75.11f), 213.62f),

new SpawnPoint(new Vector3(2375.49f, -270.02f, 84.48f), 150.01f),

new SpawnPoint(new Vector3(1529.6f, -1025.42f, 57.31f), 303.48f),

new SpawnPoint(new Vector3(2477.27f, -136.99f, 89.21f), 335.19f),

new SpawnPoint(new Vector3(2124.81f, 1381.37f, 75f), 39.03f),

new SpawnPoint(new Vector3(2471.31f, 2929.05f, 40.33f), 310.99f),

new SpawnPoint(new Vector3(1995.04f, 2598.59f, 54.06f), 141.76f),

new SpawnPoint(new Vector3(-2627.62f, 2922.35f, 16.4f), 175.27f),

new SpawnPoint(new Vector3(2920.00f, 4000.00f, 51.1f), 10.96f),

new SpawnPoint(new Vector3(2892.37f, 4027.71f, 50.89f), 199.45f),

new SpawnPoint(new Vector3(2591.48f, 520.36f, 44.49f), 181.99f),

new SpawnPoint(new Vector3(-2980.97f, 100.57f, 13.82f), 237.33f),

new SpawnPoint(new Vector3(-2275.62f, 4245.2f, 43.32f), 149.57f),

new SpawnPoint(new Vector3(-3140.68f, 908.63f, 14.18f), 5.6f),

new SpawnPoint(new Vector3(1929.91f, 6284.47f, 42.34f), 206.6f),

new SpawnPoint(new Vector3(2404.25f, 5800.16f, 45.65f), 33.84f),

new SpawnPoint(new Vector3(484.21f, 6576.69f, 26.7f), 88.32f),

new SpawnPoint(new Vector3(-569.96f, 5666.72f, 38.06f), 334.48f)

};

public Speeders1803()

{

LoadConfig();

Interval = 100;

Tick += OnTick;

ShowNotification("~g~Speeders1803~s~ loaded! " + vehicleModels.Count + " vehicles, " + pedModels.Count + " peds");

}

private void LoadConfig()

{

string iniPath = "scripts\\1803 speeders.ini";

if (!File.Exists(iniPath))

{

return;

}

ScriptSettings ini = ScriptSettings.Load(iniPath);

string models = ini.GetValue("Vehicles", "Models", "");

vehicleModels.Clear();

string[] array = models.Split(',');

foreach (string s in array)

{

string trimmed = s.Trim();

if (!string.IsNullOrEmpty(trimmed))

{

vehicleModels.Add(trimmed);

}

}

minDistance = ini.GetValue("SpawnDistance", "MinDistance", 300f);

maxDistance = ini.GetValue("SpawnDistance", "MaxDistance", 900f);

spawnIntervalSeconds = ini.GetValue("Timing", "SpawnIntervalSeconds", 10);

emergencyReactionDistance = ini.GetValue("Emergency", "ReactionDistance", 150f);

showSpawnNotifications = ini.GetValue("Notifications", "ShowSpawnNotifications", false);

}

private void OnTick(object sender, EventArgs e)

{

previousLightsState = playerLightsActive;

CheckPlayerEmergencyLights();

if (playerLightsActive)

{

SwitchAIToNormalDriving();

}

CleanupOldVehicles();

if ((DateTime.Now - lastSpawnTime).TotalSeconds >= spawnIntervalSeconds)

{

TrySpawnTrafficAIVehicle();

lastSpawnTime = DateTime.Now;

}

}

private void TrySpawnTrafficAIVehicle()

{

if (vehicleModels.Count == 0)

{

return;

}

Ped player = Game.Player.Character;

if (player == null || !player.Exists())

{

return;

}

Vector3 playerPos = player.Position;

List<int> indices = new List<int>();

for (int i = 0; i < spawnPoints.Length; i++)

{

indices.Add(i);

}

while (indices.Count > 0)

{

int index = indices[random.Next(indices.Count)];

indices.Remove(index);

SpawnPoint spawn = spawnPoints[index];

float dist = playerPos.DistanceTo(spawn.Position);

if (dist >= minDistance && dist <= maxDistance)

{

SpawnVehicleAt(spawn.Position, spawn.Heading);

break;

}

}

}

private void SpawnVehicleAt(Vector3 pos, float heading)

{

pos = World.GetNextPositionOnStreet(pos);

Vehicle closest = World.GetClosestVehicle(pos, 5f);

if (closest != null && closest.Exists())

{

return;

}

string modelName = vehicleModels[random.Next(vehicleModels.Count)];

Model model = new Model(modelName);

model.Request(2000);

if (!model.IsLoaded || !model.IsVehicle)

{

model.MarkAsNoLongerNeeded();

return;

}

Vehicle veh = World.CreateVehicle(model, pos, heading);

model.MarkAsNoLongerNeeded();

if (veh == null || !veh.Exists())

{

return;

}

veh.IsPersistent = true;

string pedModelName = pedModels[random.Next(pedModels.Count)];

Model pedModel = new Model(pedModelName);

pedModel.Request(500);

if (!pedModel.IsLoaded || !pedModel.IsPed)

{

pedModel.MarkAsNoLongerNeeded();

veh.Delete();

return;

}

Ped driver = World.CreatePed(pedModel, pos);

pedModel.MarkAsNoLongerNeeded();

if (driver == null || !driver.Exists())

{

veh.Delete();

return;

}

driver.SetIntoVehicle(veh, VehicleSeat.Driver);

driver.IsPersistent = true;

driver.BlockPermanentEvents = true;

float drivingSpeed = (float)(random.NextDouble() * 60.0 + 80.0);

StartDrivingTask(driver, veh, drivingSpeed);

spawnedAI.Add(new AIVehicle(veh, driver));

if (showSpawnNotifications)

{

ShowNotification("~g~Speeder Spawned~s~\nModel: ~y~" + modelName + "~s~");

}

}

private void SwitchAIToNormalDriving()

{

Ped player = Game.Player.Character;

if (player == null || !player.Exists())

{

return;

}

foreach (AIVehicle ai in spawnedAI)

{

if (ai.HasReactedToLights || ai.Vehicle == null || ai.Driver == null || !ai.Vehicle.Exists() || !ai.Driver.Exists())

{

continue;

}

float distanceToPlayer = ai.Vehicle.Position.DistanceTo(player.Position);

if (distanceToPlayer <= emergencyReactionDistance)

{

ai.Driver.Task.ClearAll();

ai.Driver.DrivingStyle = DrivingStyle.Normal;

ai.Driver.VehicleDrivingFlags = VehicleDrivingFlags.None;

Function.Call(GTA.Native.Hash.SET_ENTITY_AS_MISSION_ENTITY, ai.Driver.Handle, false, true);

Function.Call(GTA.Native.Hash.SET_ENTITY_AS_MISSION_ENTITY, ai.Vehicle.Handle, false, true);

ai.Driver.Task.CruiseWithVehicle(ai.Vehicle, 25f);

Function.Call(GTA.Native.Hash.SET_DRIVER_AGGRESSIVENESS, ai.Driver.Handle, 0f);

Function.Call(GTA.Native.Hash.SET_DRIVER_ABILITY, ai.Driver.Handle, 0.5f);

ai.Vehicle.IsUndriveable = false;

ai.Driver.CanBeDraggedOutOfVehicle = true;

ai.Driver.CanWrithe = false;

ai.HasReactedToLights = true;

if (showSpawnNotifications)

{

ShowNotification("~y~Speeder~s~ noticed your lights and slowed down");

}

}

}

}

private void StartDrivingTask(Ped driver, Vehicle vehicle, float mphSpeed)

{

if (driver == null || vehicle == null || !driver.Exists() || !vehicle.Exists())

{

return;

}

Vector3 dest = World.GetNextPositionOnStreet(vehicle.Position + vehicle.ForwardVector * 2000f);

Function.Call(

GTA.Native.Hash.TASK_VEHICLE_DRIVE_TO_COORD,

driver.Handle,

vehicle.Handle,

dest.X,

dest.Y,

dest.Z,

mphSpeed * 0.44704f,

1,

vehicle.Model.Hash,

786603,

10f,

10f

);

}

private void CheckPlayerEmergencyLights()

{

Ped p = Game.Player.Character;

if (p == null || !p.Exists() || !p.IsInVehicle())

{

playerLightsActive = false;

return;

}

Vehicle v = p.CurrentVehicle;

playerLightsActive = v != null && v.Exists() && Function.Call<bool>(GTA.Native.Hash.IS_VEHICLE_SIREN_ON, v.Handle);

}

private void CleanupOldVehicles()

{

Ped player = Game.Player.Character;

if (player == null || !player.Exists())

{

return;

}

for (int i = spawnedAI.Count - 1; i >= 0; i--)

{

AIVehicle ai = spawnedAI[i];

if (ai.Vehicle == null || !ai.Vehicle.Exists())

{

spawnedAI.RemoveAt(i);

}

else if (ai.Driver != null && ai.Driver.Exists() && ai.Driver.IsInVehicle(ai.Vehicle) && ai.Vehicle.Position.DistanceTo(player.Position) > maxDistance)

{

ai.Vehicle.Delete();

ai.Driver.Delete();

spawnedAI.RemoveAt(i);

}

}

}

private void ShowNotification(string message)

{

// SHVDN 3.7+ removed/changed some GTA.UI.Notification methods,

// so use the GTA native feed notification calls instead.

Function.Call(GTA.Native.Hash.BEGIN_TEXT_COMMAND_THEFEED_POST, "STRING");

Function.Call(GTA.Native.Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, message);

Function.Call(GTA.Native.Hash.END_TEXT_COMMAND_THEFEED_POST_TICKER, false, true);

}

}
