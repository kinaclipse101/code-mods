#!/bin/fish

pkill "Risk of Rain 2."

if [ -d "/run/media/icebrah/buh/gale/riskofrain2/profiles/debug/BepInEx/core/" ];
  steam "-applaunch" "632360" "--doorstop-enabled" "true" "--doorstop-target-assembly" "/run/media/icebrah/buh/gale/riskofrain2/profiles/debug/BepInEx/core/BepInEx.Preloader.dll"
end

if [ -d "/home/kina/.local/share/com.kesomannen.gale/riskofrain2/profiles/ss2debug/BepInEx/core/" ];
  steam "-applaunch" "632360" "--doorstop-enabled" "true" "--doorstop-target-assembly" "/home/kina/.local/share/com.kesomannen.gale/riskofrain2/profiles/debug/BepInEx/core/BepInEx.Preloader.dll"
end

