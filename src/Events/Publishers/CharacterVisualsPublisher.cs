using OutwardBasicChatCommands.Utility.Enemies.Visuals;
using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using OutwardModsCommunicator.EventBus;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace OutwardBasicChatCommands.Events.Publishers
{
    public class CharacterVisualsPublisher
    {
        public static void SendAddSetVisualsCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    "race",
                    ("Required. Changes character race. 1 - Auraian | 2 - Tramon | 3 - Kazite. Ex.:/setVisuals 2", null)
                },
                {
                    "hairStyle",
                    ("Required. Changes character hair style. Ex.:/setVisuals 2 15", null)
                },
                {
                    "hairColor",
                    ("Required. Changes character hair color. Ex.:/setVisuals 2 15 11", null)
                },
                {
                    "headVariation",
                    ("Required. Changes character hair variation. Ex.:/setVisuals 2 15 11 6", null)
                },
                {
                    "gender",
                    ("Optional. Changes character gender. 1 - Female | 2 - Male. Ex.:/setVisuals 2 15 11 6 1", null)
                }
            };

            Action<Character, Dictionary<string, string>> function = SetVisuals;

            var payload = new EventPayload
            {
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandName).key] = "setVisuals",
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandParameters).key] = parameters,
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandAction).key] = function,
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandDescription).key] = "Changes how your character looks.",
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandRequiresDebugMode).key] = true
            };

            EventBus.Publish(EventBusPublisher.ChatCommands_Listener, EventBusPublisher.Event_AddCommand, payload);
        }

        public static void SetVisuals(Character character, Dictionary<string, string> arguments)
        {
            try
            {
                ChatPanel panel = character?.CharacterUI?.ChatPanel;

                if (panel == null)
                {
                    OBCC.LogMessage("CharacterVisualsPublisher@SetVisuals Tried to use missing chatPanel.");
                    return;
                }

                arguments.TryGetValue("race", out string race);

                ChatHelpers.SendChatLog(panel, $"Race {race}", ChatLogStatus.Warning);

                if (!ValidateIntFromString(panel, race, "Race", out int raceIndex, 3, 1))
                    return;

                RacesHelper.races.TryGetValue((Races)(raceIndex - 1), out RaceData raceData);
                GenderData genderData = default;

                arguments.TryGetValue("gender", out string gender);

                int originalGenderInput = 0;
                if (ValidateIntFromString(panel, gender, "Gender", out int genderIndex, 2, 1, true))
                {
                    originalGenderInput = genderIndex;
                    if (genderIndex == 1)
                    {
                        genderData = raceData.GetGender(Character.Gender.Female);
                        genderIndex = (int)Character.Gender.Female;
                    }
                    else if (genderIndex == 2)
                    {
                        genderData = raceData.GetGender(Character.Gender.Male);
                        genderIndex = (int)Character.Gender.Male;
                    }
                    else
                    {
                        genderData = raceData.GetGender(character.VisualData.Gender);
                        genderIndex = (int)character.VisualData.Gender;
                    }
                }
                else
                {
                    genderData = raceData.GetGender(character.VisualData.Gender);
                    genderIndex = (int)character.VisualData.Gender;
                    originalGenderInput = genderIndex + 1;
                }

                arguments.TryGetValue("hairStyle", out string hairStyle);
                ChatHelpers.SendChatLog(panel, $"hairStyle {hairStyle}", ChatLogStatus.Warning);

                if (!ValidateIntFromString(panel, hairStyle, "Hair Style", out int hairStyleIndex, genderData.TotalHairStyles, 1))
                    return;

                arguments.TryGetValue("hairColor", out string hairColor);
                ChatHelpers.SendChatLog(panel, $"hairColor {hairColor}", ChatLogStatus.Warning);

                if (!ValidateIntFromString(panel, hairColor, "Hair Color", out int hairColorIndex, genderData.TotalHairColors, 1))
                    return;

                arguments.TryGetValue("headVariation", out string headVariation);
                ChatHelpers.SendChatLog(panel, $"headVariation {headVariation}", ChatLogStatus.Warning);

                if (!ValidateIntFromString(panel, headVariation, "Head Variation", out int headVariationIndex, genderData.TotalHeadVariations, 1))
                    return;

                int storedBodyID = character.Inventory.Equipment.EquipmentSlots[(int)EquipmentSlot.EquipmentSlotIDs.Chest]?.EquippedItem?.ItemID ?? -1;
                int storedBootsID = character.Inventory.Equipment.EquipmentSlots[(int)EquipmentSlot.EquipmentSlotIDs.Foot]?.EquippedItem?.ItemID ?? -1;
                int storedHelmID = character.Inventory.Equipment.EquipmentSlots[(int)EquipmentSlot.EquipmentSlotIDs.Helmet]?.EquippedItem?.ItemID ?? -1;

#if DEBUG
                OBCC.LogMessage($"Stored armor IDs - Body:{storedBodyID} Boots:{storedBootsID} Helm:{storedHelmID}");
                OBCC.LogMessage($"DEBUG: ENTRY - Head:{character.Visuals.Head != null}, DefaultHead:{character.Visuals.m_defaultHeadVisuals != null}, DefaultHair:{character.Visuals.m_defaultHairVisuals != null}, BodyEquip:{character.Visuals.m_equippedBodyVisuals != null}");
#endif

                int raceIndexMinusOne = raceIndex - 1;
                int hairStyleIndexMinusOne = hairStyleIndex - 1;
                int hairColorIndexMinusOne = hairColorIndex - 1;
                int headVariationIndexMinusOne = headVariationIndex - 1;

                int characterGender = (originalGenderInput == 1) ? (int)Character.Gender.Female : (int)Character.Gender.Male;
                int visualGender = (originalGenderInput == 1) ? 1 : 0;

#if DEBUG
                OBCC.LogMessage($"DEBUG: originalGenderInput={originalGenderInput}, characterGender={characterGender}, visualGender={visualGender}, race={raceIndexMinusOne}");
#endif

                character.VisualData.Gender = (Character.Gender)characterGender;
                character.VisualData.SkinIndex = raceIndexMinusOne;
                character.VisualData.HairStyleIndex = hairStyleIndexMinusOne;
                character.VisualData.HairColorIndex = hairColorIndexMinusOne;
                character.VisualData.HeadVariationIndex = headVariationIndexMinusOne;

                character.Visuals.UseDefaultVisuals = true;

                var oldEquippedBody = character.Visuals.m_equippedBodyVisuals;
                var oldEquippedBoots = character.Visuals.m_equippedFootVisuals;
                var oldEquippedHelm = character.Visuals.m_equippedHelmVisuals;
                var oldDefaultHead = character.Visuals.m_defaultHeadVisuals;
                var oldDefaultHair = character.Visuals.m_defaultHairVisuals;
                var oldDefaultBody = character.Visuals.m_defaultBodyVisuals;
                var oldDefaultFeet = character.Visuals.m_defaultFootVisuals;

                var oldActiveHead = character.Visuals.ActiveVisualsHead;
                var oldActiveBody = character.Visuals.ActiveVisualsBody;
                var oldActiveFoot = character.Visuals.ActiveVisualsFoot;

                List<GameObject> oldHeadGameObjects = new List<GameObject>();
                if (character.Visuals.Head != null && character.Visuals.Head.gameObject != null)
                    oldHeadGameObjects.Add(character.Visuals.Head.gameObject);
                if (character.Visuals.m_defaultHeadVisuals != null && character.Visuals.m_defaultHeadVisuals.gameObject != null)
                    oldHeadGameObjects.Add(character.Visuals.m_defaultHeadVisuals.gameObject);

                foreach (var preview in character.Visuals.m_armorVisualPreview)
                {
                    if (preview.Value != null && preview.Value.gameObject != null)
                        UnityEngine.Object.Destroy(preview.Value.gameObject);
                }
                character.Visuals.m_armorVisualPreview.Clear();

                if (oldDefaultBody != null && oldDefaultBody.gameObject != null)
                    UnityEngine.Object.Destroy(oldDefaultBody.gameObject);
                if (oldDefaultFeet != null && oldDefaultFeet.gameObject != null)
                    UnityEngine.Object.Destroy(oldDefaultFeet.gameObject);

#if DEBUG
                OBCC.LogMessage($"DEBUG: PRE-LC - Head:{character.Visuals.Head != null}, DefaultHead:{character.Visuals.m_defaultHeadVisuals != null}, DefaultHair:{character.Visuals.m_defaultHairVisuals != null}");
                LogAllHeadGameObjects(character.Visuals, "PRE-LC-HEAD");
#endif

                DestroyAllOldHeadVisuals(character.Visuals);
                
                character.Visuals.LoadCharacterCreationHead(raceIndexMinusOne, visualGender, headVariationIndexMinusOne);

                bool helmEquipped = character.Visuals.m_equippedHelmVisuals != null;
                if (helmEquipped && character.Visuals.m_defaultHeadVisuals != null && character.Visuals.m_defaultHeadVisuals.gameObject != null)
                {
                    UnityEngine.Object.Destroy(character.Visuals.m_defaultHeadVisuals.gameObject);
                }

#if DEBUG
                OBCC.LogMessage("DEBUG: After LoadCharacterCreationHead");
                OBCC.LogMessage($"DEBUG: POST-LC-Head - Head:{character.Visuals.Head != null}, DefaultHead:{character.Visuals.m_defaultHeadVisuals != null}, DefaultHair:{character.Visuals.m_defaultHairVisuals != null}");
                LogAllHeadGameObjects(character.Visuals, "POST-LC-HEAD");
#endif
                character.Visuals.LoadCharacterCreationHair(hairStyleIndexMinusOne, hairColorIndexMinusOne);
#if DEBUG
                OBCC.LogMessage("DEBUG: After LoadCharacterCreationHair");
                OBCC.LogMessage($"DEBUG: POST-LC-Hair - Head:{character.Visuals.Head != null}, DefaultHead:{character.Visuals.m_defaultHeadVisuals != null}, DefaultHair:{character.Visuals.m_defaultHairVisuals != null}");
#endif

                DestroyAllOldBodyVisuals(character.Visuals);
                character.Visuals.LoadCharacterCreationBody(visualGender, raceIndexMinusOne);
                bool bodyArmorEquipped = character.Visuals.m_equippedBodyVisuals != null;
                if (bodyArmorEquipped && character.Visuals.m_defaultBodyVisuals != null && character.Visuals.m_defaultBodyVisuals.gameObject != null)
                {
                    UnityEngine.Object.Destroy(character.Visuals.m_defaultBodyVisuals.gameObject);
                }
#if DEBUG
                OBCC.LogMessage("DEBUG: After LoadCharacterCreationBody");
                LogAllBodyGameObjects(character.Visuals, "POST-LC-BODY");
#endif

                DestroyAllOldFeetVisuals(character.Visuals);
                character.Visuals.LoadCharacterCreationBoots(visualGender, raceIndexMinusOne);
                bool bootsEquipped = character.Visuals.m_equippedFootVisuals != null;
                if (bootsEquipped && character.Visuals.m_defaultFootVisuals != null && character.Visuals.m_defaultFootVisuals.gameObject != null)
                {
                    UnityEngine.Object.Destroy(character.Visuals.m_defaultFootVisuals.gameObject);
                }
#if DEBUG
                OBCC.LogMessage("DEBUG: After LoadCharacterCreationBoots");
                LogAllFeetGameObjects(character.Visuals, "POST-LC-FEET");
#endif

#if DEBUG
                try
                {
                    OBCC.LogMessage($"DEBUG: After LC - Head={character.Visuals.Head != null}, ActiveBody={character.Visuals.ActiveVisualsBody != null}, ActiveFoot={character.Visuals.ActiveVisualsFoot != null}");
                    OBCC.LogMessage($"DEBUG: After LC - m_equippedBodyVisuals={character.Visuals.m_equippedBodyVisuals != null}, m_equippedFootVisuals={character.Visuals.m_equippedFootVisuals != null}");
                    OBCC.LogMessage($"DEBUG: FALLBACK-CHECK - Head:{character.Visuals.Head != null}, DefaultHead:{character.Visuals.m_defaultHeadVisuals != null}, DefaultHair:{character.Visuals.m_defaultHairVisuals != null}, HelmEquip:{character.Visuals.m_equippedHelmVisuals != null}, ActiveHead:{character.Visuals.ActiveVisualsHead != null}");
                }
                catch (Exception ex)
                {
                    OBCC.LogMessage($"DEBUG: state check error: {ex.Message}");
                }
#endif

                if (character.Visuals.Head == null && character.Visuals.m_defaultHeadVisuals != null)
                {
#if DEBUG
                    OBCC.LogMessage("DEBUG: APPLYING FALLBACK - Setting Head = DefaultHeadVisuals.transform");
#endif
                    character.Visuals.Head = character.Visuals.m_defaultHeadVisuals.transform;
                    if (character.Visuals.Head != null && character.Visuals.Head.gameObject != null)
                    {
                        character.Visuals.Head.gameObject.SetActive(true);
                    }
                }
                else if (character.Visuals.Head != null && character.Visuals.Head.gameObject != null && !character.Visuals.Head.gameObject.activeSelf)
                {
#if DEBUG
                    OBCC.LogMessage("DEBUG: Ensuring Head GameObject is active");
#endif
                    character.Visuals.Head.gameObject.SetActive(true);
                }
#if DEBUG
                OBCC.LogMessage($"DEBUG: POST-FALLBACK - Head:{character.Visuals.Head != null}, ActiveHead:{character.Visuals.ActiveVisualsHead != null}");
#endif
                if (character.Visuals.m_defaultHairVisuals != null && character.Visuals.m_defaultHairVisuals.transform != null)
                {
                    bool needsFallback = false;
                    try { needsFallback = character.Visuals.m_defaultHairVisuals.transform.parent == null || !character.Visuals.m_defaultHairVisuals.transform.parent.Equals(character.Visuals.Head); } catch { needsFallback = true; }
                    if (needsFallback)
                    {
#if DEBUG
                        OBCC.LogMessage("DEBUG: APPLYING FALLBACK - Re-parenting hair to head");
#endif
                        character.Visuals.m_defaultHairVisuals.transform.SetParent(character.Visuals.Head, false);
                    }
                    if (character.Visuals.m_defaultHairVisuals.transform.gameObject != null && !character.Visuals.m_defaultHairVisuals.transform.gameObject.activeSelf)
                    {
#if DEBUG
                        OBCC.LogMessage("DEBUG: Ensuring Hair GameObject is active");
#endif
                        character.Visuals.m_defaultHairVisuals.transform.gameObject.SetActive(true);
                    }
                }

                bool gameAlreadyEquippedBody = character.Visuals.m_equippedBodyVisuals != null;
                bool gameAlreadyEquippedBoots = character.Visuals.m_equippedFootVisuals != null;
                bool gameAlreadyEquippedHelm = character.Visuals.m_equippedHelmVisuals != null;

#if DEBUG
                OBCC.LogMessage($"DEBUG: gameAlreadyEquipped - Body:{gameAlreadyEquippedBody}, Boots:{gameAlreadyEquippedBoots}, Helm:{gameAlreadyEquippedHelm}, DefaultHead:{character.Visuals.m_defaultHeadVisuals != null}");
#endif

                if (gameAlreadyEquippedBody && character.Visuals.m_defaultBodyVisuals != null)
                {
                    character.Visuals.m_defaultBodyVisuals.gameObject.SetActive(false);
                }
                else if (!gameAlreadyEquippedBody && character.Visuals.m_defaultBodyVisuals != null)
                {
                    character.Visuals.m_defaultBodyVisuals.gameObject.SetActive(true);
                }
                if (gameAlreadyEquippedBoots && character.Visuals.m_defaultFootVisuals != null)
                {
                    character.Visuals.m_defaultFootVisuals.gameObject.SetActive(false);
                }
                else if (!gameAlreadyEquippedBoots && character.Visuals.m_defaultFootVisuals != null)
                {
                    character.Visuals.m_defaultFootVisuals.gameObject.SetActive(true);
                }

                try
                {
                    var visualsType = character.Visuals.GetType();
                    var reinitMethod = visualsType
                        .GetMethod("CheckLoadSkinnedMeshCenterSize", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (reinitMethod != null)
                    {
                        reinitMethod.Invoke(character.Visuals, null);
                    }
                }
                catch (Exception ex)
                {
#if DEBUG
                    OBCC.LogMessage($"DEBUG: reinit error: {ex.Message}");
#endif
                }

                var newVisualsSet = new HashSet<Transform>();
                if (character.Visuals.Head != null)
                    newVisualsSet.Add(character.Visuals.Head);
                if (character.Visuals.DefaultHeadVisuals != null)
                    newVisualsSet.Add(character.Visuals.DefaultHeadVisuals.transform);
                if (character.Visuals.DefaultHairVisuals != null)
                    newVisualsSet.Add(character.Visuals.DefaultHairVisuals.transform);
                if (character.Visuals.DefaultBodyVisuals != null)
                    newVisualsSet.Add(character.Visuals.DefaultBodyVisuals.transform);
                if (character.Visuals.DefaultFootVisuals != null)
                    newVisualsSet.Add(character.Visuals.DefaultFootVisuals.transform);
                if (character.Visuals.ActiveVisualsHead != null)
                    newVisualsSet.Add(character.Visuals.ActiveVisualsHead.transform);
                if (character.Visuals.ActiveVisualsBody != null)
                    newVisualsSet.Add(character.Visuals.ActiveVisualsBody.transform);
                if (character.Visuals.ActiveVisualsFoot != null)
                    newVisualsSet.Add(character.Visuals.ActiveVisualsFoot.transform);

                foreach (Transform child in character.Visuals.transform)
                {
                    if (!newVisualsSet.Contains(child) && !child.name.Contains("Mech_arma") && 
                        !child.name.Contains("HitBox") && !child.name.Contains("BlockTrans") && 
                        !child.name.Contains("UnarmedHitDetector") && !child.name.Contains("HoriControl") &&
                        !child.name.Contains("mdl_cha"))
                    {
                        UnityEngine.Object.Destroy(child.gameObject);
                    }
                }

#if DEBUG
                ChatHelpers.SendChatLog(panel, $"Set gender: {(Character.Gender)genderIndex} index: {genderIndex}", ChatLogStatus.Success);
#else
                ChatHelpers.SendChatLog(panel, $"Set gender: {(Character.Gender)genderIndex}", ChatLogStatus.Success);
#endif

#if DEBUG
                OBCC.LogMessage("DEBUG: Skipping armor re-equip for debugging - will be re-enabled later");
#endif

                try
                {
#if DEBUG
                    OBCC.LogMessage($"DEBUG: Before re-equip - storedBodyID:{storedBodyID}, storedBootsID:{storedBootsID}, gameAlreadyEquippedBody:{gameAlreadyEquippedBody}");
#endif
                    bool skipArmorReequip = false;
                    if (skipArmorReequip)
                    {
                        OBCC.LogMessage("DEBUG: Armor re-equip disabled for debugging");
                    }
                    else if (storedBodyID > 0 && !gameAlreadyEquippedBody)
                    {
                        var armorPrefab = ResourcesPrefabManager.Instance.GetItemPrefab(storedBodyID) as Armor;
#if DEBUG
                        OBCC.LogMessage($"DEBUG: Body armor prefab check - ID:{storedBodyID}, PrefabNull:{armorPrefab == null}, Type:{armorPrefab?.GetType().Name}");
#endif
                        if (armorPrefab != null)
                        {
                            var visualTransform = GetArmorVisualTransform(armorPrefab);
                            if (visualTransform != null)
                            {
                                var newVisual = UnityEngine.Object.Instantiate(visualTransform);
                                var bodyVisual = newVisual.GetComponent<ArmorVisuals>();
                                if (bodyVisual != null)
                                {
                                    character.Visuals.EquipVisuals(EquipmentSlot.EquipmentSlotIDs.Chest, bodyVisual);
                                }
                            }
#if DEBUG
                            else
                            {
                                OBCC.LogMessage("DEBUG: Body visualTransform is null");
                            }
#endif
                        }
                    }

                    if (storedBootsID > 0 && !gameAlreadyEquippedBoots)
                    {
                        var bootsPrefab = ResourcesPrefabManager.Instance.GetItemPrefab(storedBootsID) as Armor;
#if DEBUG
                        OBCC.LogMessage($"DEBUG: Boots armor prefab check - ID:{storedBootsID}, PrefabNull:{bootsPrefab == null}");
#endif
                        if (bootsPrefab != null)
                        {
                            var visualTransform = GetArmorVisualTransform(bootsPrefab);
                            if (visualTransform != null)
                            {
                                var newVisual = UnityEngine.Object.Instantiate(visualTransform);
                                var bootsVisual = newVisual.GetComponent<ArmorVisuals>();
                                if (bootsVisual != null)
                                {
                                    character.Visuals.EquipVisuals(EquipmentSlot.EquipmentSlotIDs.Foot, bootsVisual);
                                }
                            }
#if DEBUG
                            else
                            {
                                OBCC.LogMessage("DEBUG: Boots visualTransform is null");
                            }
#endif
                        }
                    }

                    if (storedHelmID > 0 && !gameAlreadyEquippedHelm)
                    {
                        var helmPrefab = ResourcesPrefabManager.Instance.GetItemPrefab(storedHelmID) as Armor;
#if DEBUG
                        OBCC.LogMessage($"DEBUG: Helm armor prefab check - ID:{storedHelmID}, PrefabNull:{helmPrefab == null}");
#endif
                        if (helmPrefab != null)
                        {
                            var visualTransform = GetArmorVisualTransform(helmPrefab);
                            if (visualTransform != null)
                            {
                                var newVisual = UnityEngine.Object.Instantiate(visualTransform);
                                var helmVisual = newVisual.GetComponent<ArmorVisuals>();
                                if (helmVisual != null)
                                {
                                    character.Visuals.EquipVisuals(EquipmentSlot.EquipmentSlotIDs.Helmet, helmVisual);
                                }
                            }
#if DEBUG
                            else
                            {
                                OBCC.LogMessage("DEBUG: Helm visualTransform is null");
                            }
#endif
                        }
                    }
                }
                catch (Exception ex)
                {
#if DEBUG
                    OBCC.LogMessage($"Armor re-equip error: {ex.Message}");
#endif
                }

                bool bodyEquippedAfterReequip = character.Visuals.m_equippedBodyVisuals != null;
                HandleDefaultBodyVisibility(character.Visuals, bodyEquippedAfterReequip, 
                    character.Visuals.m_defaultBodyVisuals, character.Visuals.m_defaultFootVisuals);

                character.Visuals.m_helmVisualChanged = true;
                character.Visuals.m_armorVisualChanged = true;
                character.Visuals.m_footVisualChanged = true;

                ChatHelpers.SendChatLog(panel, $"Changed Character Visual Data.", ChatLogStatus.Success);
            }
            catch(Exception Ex)
            {
                OBCC.LogMessage($"While setting visuals we encontered an error:{Ex}");
            }
        }

        public static bool ValidateIntFromString(ChatPanel panel,  string variable, string variableName, out int result, int max = 3, int min = 0, bool silent = false)
        {
            result = -1;

            if(string.IsNullOrWhiteSpace(variable))
            {
                if(!silent)
                    ChatHelpers.SendChatLog(panel, $"{variableName} argument is required!", ChatLogStatus.Error);
                return false;
            }

            int.TryParse(variable, out int index);
            result = index;

            if(index < min)
            {
                if(!silent)
                    ChatHelpers.SendChatLog(panel, $"{variableName} argument value is too small! Minimum {min} is allowed.", ChatLogStatus.Error);
                return false;
            }

            if(index > max)
            {
                if(!silent)
                    ChatHelpers.SendChatLog(panel, $"{variableName} argument value is too big! Maximum {max} is allowed.", ChatLogStatus.Error);
                return false;
            }

            return true;
        }

        private static Transform GetArmorVisualTransform(Armor armorPrefab)
        {
            if (armorPrefab == null)
                return null;

            ItemVisual specialVisual = ItemManager.GetSpecialVisuals(armorPrefab);
            if (specialVisual != null)
                return specialVisual.transform;

            return armorPrefab.GetItemVisual();
        }

        private static void DeactivateOldActiveVisuals(CharacterVisuals visuals, Component oldHead, Component oldBody, Component oldFoot)
        {
            var newActiveHead = visuals.ActiveVisualsHead as Component;
            if (oldHead != null && oldHead.gameObject != null && oldHead != newActiveHead)
            {
                oldHead.gameObject.SetActive(false);
            }

            var newActiveBody = visuals.ActiveVisualsBody as Component;
            if (oldBody != null && oldBody.gameObject != null && oldBody != newActiveBody)
            {
                oldBody.gameObject.SetActive(false);
            }

            var newActiveFoot = visuals.ActiveVisualsFoot as Component;
            if (oldFoot != null && oldFoot.gameObject != null && oldFoot != newActiveFoot)
            {
                oldFoot.gameObject.SetActive(false);
            }
        }

        private static void HandleHeadVisibility(CharacterVisuals visuals, bool helmEquipped)
        {
            var defaultHead = visuals.m_defaultHeadVisuals;
            var equippedHead = visuals.m_equippedHelmVisuals;

            if (helmEquipped && equippedHead != null && equippedHead.gameObject != null)
            {
                if (defaultHead != null && defaultHead.gameObject != null)
                    defaultHead.gameObject.SetActive(false);
            }
            else if (!helmEquipped && defaultHead != null && defaultHead.gameObject != null)
            {
                defaultHead.gameObject.SetActive(true);
            }
        }

        private static void HandleBodyVisibility(CharacterVisuals visuals, bool bodyArmorEquipped)
        {
            var defaultBody = visuals.m_defaultBodyVisuals;
            var equippedBody = visuals.m_equippedBodyVisuals;

            if (bodyArmorEquipped && equippedBody != null && equippedBody.gameObject != null)
            {
                if (defaultBody != null && defaultBody.gameObject != null)
                    defaultBody.gameObject.SetActive(false);
            }
            else if (!bodyArmorEquipped && defaultBody != null && defaultBody.gameObject != null)
            {
                defaultBody.gameObject.SetActive(true);
                if (equippedBody != null && equippedBody.gameObject != null)
                    equippedBody.gameObject.SetActive(false);
            }
        }

        private static void HandleFeetVisibility(CharacterVisuals visuals, bool bootsEquipped)
        {
            var defaultFeet = visuals.m_defaultFootVisuals;
            var equippedFeet = visuals.m_equippedFootVisuals;

            if (bootsEquipped && equippedFeet != null && equippedFeet.gameObject != null)
            {
                if (defaultFeet != null && defaultFeet.gameObject != null)
                    defaultFeet.gameObject.SetActive(false);
            }
            else if (!bootsEquipped && defaultFeet != null && defaultFeet.gameObject != null)
            {
                defaultFeet.gameObject.SetActive(true);
                if (equippedFeet != null && equippedFeet.gameObject != null)
                    equippedFeet.gameObject.SetActive(false);
            }
        }

        private static void HandleDefaultBodyVisibility(CharacterVisuals visuals, bool armorEquipped, Component defaultBody, Component defaultFeet)
        {
            if (armorEquipped)
            {
                if (defaultBody != null && defaultBody.gameObject != null)
                    defaultBody.gameObject.SetActive(false);
                if (defaultFeet != null && defaultFeet.gameObject != null)
                    defaultFeet.gameObject.SetActive(false);
            }
            else
            {
                if (defaultBody != null && defaultBody.gameObject != null)
                    defaultBody.gameObject.SetActive(true);
                if (defaultFeet != null && defaultFeet.gameObject != null)
                    defaultFeet.gameObject.SetActive(true);
            }
        }

        private static void DestroyAllOldHeadVisuals(CharacterVisuals visuals)
        {
            List<GameObject> toDestroy = new List<GameObject>();
            foreach (Transform child in visuals.transform)
            {
                if (child.name.Contains("Head"))
                {
                    toDestroy.Add(child.gameObject);
                }
            }
            foreach (var go in toDestroy)
            {
                UnityEngine.Object.Destroy(go);
            }
        }

        private static void DestroyAllOldBodyVisuals(CharacterVisuals visuals)
        {
            List<GameObject> toDestroy = new List<GameObject>();
            foreach (Transform child in visuals.transform)
            {
                if (child.name.Contains("Body") || child.name.Contains("FBody"))
                {
                    toDestroy.Add(child.gameObject);
                }
            }
            foreach (var go in toDestroy)
            {
                UnityEngine.Object.Destroy(go);
            }
        }

        private static void DestroyAllOldFeetVisuals(CharacterVisuals visuals)
        {
            List<GameObject> toDestroy = new List<GameObject>();
            foreach (Transform child in visuals.transform)
            {
                if (child.name.Contains("Foot") || child.name.Contains("Feet") || child.name.Contains("FFeet"))
                {
                    toDestroy.Add(child.gameObject);
                }
            }
            foreach (var go in toDestroy)
            {
                UnityEngine.Object.Destroy(go);
            }
        }

#if DEBUG
        private static void LogAllHeadGameObjects(CharacterVisuals visuals, string phase)
        {
            string heads = "";
            foreach (Transform child in visuals.transform)
            {
                if (child.name.Contains("Head") || child.name.Contains("head"))
                {
                    heads += $"[{child.name}:active={child.gameObject.activeSelf}] ";
                }
            }
            OBCC.LogMessage($"DEBUG: {phase} - HeadGOs: {heads}");
            OBCC.LogMessage($"DEBUG: {phase} - m_defaultHeadVisuals={(visuals.m_defaultHeadVisuals != null ? visuals.m_defaultHeadVisuals.name + ":active=" + visuals.m_defaultHeadVisuals.gameObject.activeSelf : "null")}");
            OBCC.LogMessage($"DEBUG: {phase} - m_equippedHelmVisuals={(visuals.m_equippedHelmVisuals != null ? visuals.m_equippedHelmVisuals.name + ":active=" + visuals.m_equippedHelmVisuals.gameObject.activeSelf : "null")}");
        }

        private static void LogAllBodyGameObjects(CharacterVisuals visuals, string phase)
        {
            string bodies = "";
            foreach (Transform child in visuals.transform)
            {
                if (child.name.Contains("Body") || child.name.Contains("FBody"))
                {
                    bodies += $"[{child.name}:active={child.gameObject.activeSelf}] ";
                }
            }
            OBCC.LogMessage($"DEBUG: {phase} - BodyGOs: {bodies}");
            OBCC.LogMessage($"DEBUG: {phase} - m_defaultBodyVisuals={(visuals.m_defaultBodyVisuals != null ? visuals.m_defaultBodyVisuals.name + ":active=" + visuals.m_defaultBodyVisuals.gameObject.activeSelf : "null")}");
            OBCC.LogMessage($"DEBUG: {phase} - m_equippedBodyVisuals={(visuals.m_equippedBodyVisuals != null ? visuals.m_equippedBodyVisuals.name + ":active=" + visuals.m_equippedBodyVisuals.gameObject.activeSelf : "null")}");
        }

        private static void LogAllFeetGameObjects(CharacterVisuals visuals, string phase)
        {
            string feet = "";
            foreach (Transform child in visuals.transform)
            {
                if (child.name.Contains("Foot") || child.name.Contains("Feet") || child.name.Contains("FFeet"))
                {
                    feet += $"[{child.name}:active={child.gameObject.activeSelf}] ";
                }
            }
            OBCC.LogMessage($"DEBUG: {phase} - FeetGOs: {feet}");
            OBCC.LogMessage($"DEBUG: {phase} - m_defaultFootVisuals={(visuals.m_defaultFootVisuals != null ? visuals.m_defaultFootVisuals.name + ":active=" + visuals.m_defaultFootVisuals.gameObject.activeSelf : "null")}");
            OBCC.LogMessage($"DEBUG: {phase} - m_equippedFootVisuals={(visuals.m_equippedFootVisuals != null ? visuals.m_equippedFootVisuals.name + ":active=" + visuals.m_equippedFootVisuals.gameObject.activeSelf : "null")}");
        }
#endif
    }
}
