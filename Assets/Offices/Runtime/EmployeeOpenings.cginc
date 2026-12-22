// District lifts and lobby panels are baked into the building geometry.
// Slide their visible edges apart only while an employee uses the threshold.
float4 _StaffLiftOpening, _StaffLobbyOpening;
void StaffOpenings(float3 world)
{
    if (_StaffLiftOpening.z + _StaffLobbyOpening.z == 0 || world.y < .03 || world.y > 1.94) return;
    float2 lift = abs(world.xz - _StaffLiftOpening.xy);
    if (_StaffLiftOpening.w > .5) lift = lift.yx;
    if (lift.x < _StaffLiftOpening.z && lift.y < .26) discard;
    float2 lobby = abs(world.xz - _StaffLobbyOpening.xy);
    if (lobby.x < _StaffLobbyOpening.z && lobby.y < .36) discard;
}
