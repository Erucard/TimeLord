/////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Audiokinetic Wwise generated include file. Do not edit.
//
/////////////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __WWISE_IDS_H__
#define __WWISE_IDS_H__

#include <AK/SoundEngine/Common/AkTypes.h>

namespace AK
{
    namespace EVENTS
    {
        static const AkUniqueID BOSSATTACKMELEE = 1168024830U;
        static const AkUniqueID BOSSATTACKRANGED = 3131012571U;
        static const AkUniqueID BOSSDAMAGED = 3624564103U;
        static const AkUniqueID BOSSDEATH = 1481017468U;
        static const AkUniqueID BOSSEMOTE = 961854946U;
        static const AkUniqueID BOSSINIT = 2672664372U;
        static const AkUniqueID BOSSLOCOMOTION = 2432628821U;
        static const AkUniqueID BOSSPROJECTILEFIRE = 2885679139U;
        static const AkUniqueID BOSSPROJECTILEHIT = 4138701998U;
        static const AkUniqueID BOSSPROJECTILEMOVEMENT = 4227081736U;
        static const AkUniqueID BREAKABLE = 3758720450U;
        static const AkUniqueID BUTTONHOVER = 3035572085U;
        static const AkUniqueID BUTTONPRESS1 = 2952339447U;
        static const AkUniqueID BUTTONPRESS2 = 2952339444U;
        static const AkUniqueID CHECKPOINT = 612075679U;
        static const AkUniqueID COMPANIONATTACK = 1638984269U;
        static const AkUniqueID COMPANIONDAMAGED = 3420729706U;
        static const AkUniqueID COMPANIONDEATH = 39258001U;
        static const AkUniqueID COMPANIONJUMP = 1547116521U;
        static const AkUniqueID COMPANIONLAND = 2682954982U;
        static const AkUniqueID COMPANIONLOCOMOTION = 1846499130U;
        static const AkUniqueID ENEMYATTACK = 2144693767U;
        static const AkUniqueID ENEMYDAMAGED = 2974701036U;
        static const AkUniqueID ENEMYDEATH = 3249137159U;
        static const AkUniqueID ENEMYEMOTE = 2001717641U;
        static const AkUniqueID ENEMYLOCOMOTION = 3030856804U;
        static const AkUniqueID ENEMYWALKING = 3746717664U;
        static const AkUniqueID FINALDOOR = 4137697555U;
        static const AkUniqueID GAMELOWTIME = 1910854296U;
        static const AkUniqueID GAMEOVER = 4158285989U;
        static const AkUniqueID GAMESHIFT = 1473573677U;
        static const AkUniqueID GAMESTART = 4058101365U;
        static const AkUniqueID GAMESTOP = 2409465559U;
        static const AkUniqueID GAMEWIN = 1776280627U;
        static const AkUniqueID MENUSTART = 1447920996U;
        static const AkUniqueID MENUSTOP = 1074254744U;
        static const AkUniqueID PLAYERABILITYFREEZE = 4258961229U;
        static const AkUniqueID PLAYERATTACKMELEE = 3977202662U;
        static const AkUniqueID PLAYERATTACKRANGED = 1528642147U;
        static const AkUniqueID PLAYERBLOCK = 2425977305U;
        static const AkUniqueID PLAYERDAMAGED = 4055688079U;
        static const AkUniqueID PLAYERDASH = 2525052962U;
        static const AkUniqueID PLAYERDEATH = 1656947812U;
        static const AkUniqueID PLAYERINIT = 748400492U;
        static const AkUniqueID PLAYERJUMP = 4008126242U;
        static const AkUniqueID PLAYERLAND = 846198821U;
        static const AkUniqueID PLAYERLOCOMOTION = 2343802269U;
        static const AkUniqueID PLAYERLOWHEALTH = 708819110U;
        static const AkUniqueID PLAYERTIMEUNFREEZE = 3344349745U;
        static const AkUniqueID SMALLCLOCK = 370198400U;
    } // namespace EVENTS

    namespace STATES
    {
        namespace GAMESTATE
        {
            static const AkUniqueID GROUP = 4091656514U;

            namespace STATE
            {
                static const AkUniqueID GAME = 702482391U;
                static const AkUniqueID MENU = 2607556080U;
                static const AkUniqueID NONE = 748895195U;
            } // namespace STATE
        } // namespace GAMESTATE

        namespace TIMEFREEZE
        {
            static const AkUniqueID GROUP = 1537262887U;

            namespace STATE
            {
                static const AkUniqueID NONE = 748895195U;
                static const AkUniqueID TIMEFROZEN = 814666100U;
                static const AkUniqueID TIMENORMAL = 4059012047U;
            } // namespace STATE
        } // namespace TIMEFREEZE

    } // namespace STATES

    namespace SWITCHES
    {
        namespace LOCATIONSWITCH
        {
            static const AkUniqueID GROUP = 3950492044U;

            namespace SWITCH
            {
                static const AkUniqueID BOSS = 1560169506U;
                static const AkUniqueID CASTLE = 129146593U;
                static const AkUniqueID FOREST = 491961918U;
                static const AkUniqueID FUTURE = 3817728376U;
                static const AkUniqueID MENU = 2607556080U;
            } // namespace SWITCH
        } // namespace LOCATIONSWITCH

        namespace SURFACESWITCH
        {
            static const AkUniqueID GROUP = 3143981078U;

            namespace SWITCH
            {
                static const AkUniqueID GRASS = 4248645337U;
                static const AkUniqueID STONE = 1216965916U;
                static const AkUniqueID WOOD = 2058049674U;
            } // namespace SWITCH
        } // namespace SURFACESWITCH

    } // namespace SWITCHES

    namespace GAME_PARAMETERS
    {
        static const AkUniqueID BOSSHEALTH = 131068444U;
        static const AkUniqueID BOSSSPEED = 2303860611U;
        static const AkUniqueID DUCKRTPC = 716936775U;
        static const AkUniqueID LEVELPROGRESS = 2549870240U;
        static const AkUniqueID MASTERTIME = 3200511564U;
        static const AkUniqueID PLAYERHEALTH = 151362964U;
    } // namespace GAME_PARAMETERS

    namespace BANKS
    {
        static const AkUniqueID INIT = 1355168291U;
        static const AkUniqueID MAIN = 3161908922U;
    } // namespace BANKS

    namespace BUSSES
    {
        static const AkUniqueID AMBIENCEBUS = 612772313U;
        static const AkUniqueID BOSSBUS = 1378911144U;
        static const AkUniqueID ENEMYBUS = 661188923U;
        static const AkUniqueID MASTER_AUDIO_BUS = 3803692087U;
        static const AkUniqueID MISCBUS = 4265751065U;
        static const AkUniqueID MUSICAMBIENCEBUS = 1320062728U;
        static const AkUniqueID MUSICBUS = 2886307548U;
        static const AkUniqueID PLAYERBUS = 3966895392U;
        static const AkUniqueID SFXBUS = 3803850708U;
    } // namespace BUSSES

    namespace AUDIO_DEVICES
    {
        static const AkUniqueID NO_OUTPUT = 2317455096U;
        static const AkUniqueID SYSTEM = 3859886410U;
    } // namespace AUDIO_DEVICES

}// namespace AK

#endif // __WWISE_IDS_H__
