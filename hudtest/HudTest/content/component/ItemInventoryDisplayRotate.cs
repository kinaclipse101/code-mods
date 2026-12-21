using System;
using System.Collections.Generic;
using RoR2;
using RoR2.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace HudTest.content.component;

[RequireComponent(typeof(ItemInventoryDisplay))]
public class ItemInventoryDisplayRotate : MonoBehaviour
{
	public ItemInventoryDisplay inventoryDisplay;
	public List<ItemIconTransformTargeter> iitt = [];

	public void Start()
	{
		inventoryDisplay = GetComponent<ItemInventoryDisplay>();
		if (inventoryDisplay.itemIcons != null)
		{
			foreach (var itemIcon in inventoryDisplay.itemIcons)
			{
				iitt.Add(itemIcon.gameObject.GetComponent<ItemIconTransformTargeter>());
			}
		}
		
		HudTest.removeIndexAt += RemoveIndexAt;
		HudTest.addIndex += AddIndex;
	}

	private void AddIndex()
	{
		iitt.Add(inventoryDisplay.itemIcons[^1].gameObject.GetComponent<ItemIconTransformTargeter>());
	}

	private void RemoveIndexAt(int removedIndex)
	{
		iitt.RemoveAt(removedIndex);
	}

	public float startUpRadius = 40f;
	public float rotateSpeed = 0.1f;
	public float currentRadius;
	public float instanceSpeed;

	public void Update()
	{
		currentRadius = startUpRadius + inventoryDisplay.itemIcons.Count * 20f;
		for (int i = 0; i < inventoryDisplay.itemIcons.Count; i++)
		{
			float instanceRot = (360f / inventoryDisplay.itemIcons.Count) * (i + 1) + instanceSpeed;
			float x = (float)(currentRadius * Math.Cos(Math.PI * instanceRot / 180.0));
			float y = (float)(currentRadius * Math.Sin(Math.PI * instanceRot / 180.0));
			iitt[i].targetLocalPos = new Vector3(x, y, 0);
			//inventoryDisplay.itemIcons[i].transform.localPosition = new Vector3(x, y, 0);
			
			instanceSpeed += rotateSpeed;
			if (instanceSpeed >= 360)
				instanceSpeed = 0;
		}
	}
/*
	private static bool ItemIsVisible(ItemIndex itemIndex)
	{
		ItemDef itemDef = ItemCatalog.GetItemDef(itemIndex);
		if (itemDef)
		{
			return !itemDef.hidden;
		}
		return false;
	}

	private void AllocateIcons(int desiredItemCount)
	{
		if (desiredItemCount != itemIcons.Count)
		{
			while (itemIcons.Count > desiredItemCount)
			{
				UnityEngine.Object.Destroy(itemIcons[^1].gameObject);
				itemIcons.RemoveAt(itemIcons.Count - 1);
			}
			CalculateLayoutValues(out var v, desiredItemCount);
			while (itemIcons.Count < desiredItemCount)
			{
				ItemIcon component = UnityEngine.Object.Instantiate(itemIconPrefab, rectTransform).GetComponent<ItemIcon>();
				itemIcons.Add(component);
				component.OnItemClicked = (Action)Delegate.Combine(component.OnItemClicked, (Action)delegate
				{
					onItemClicked?.Invoke();
				});
				LayoutIndividualIcon(in v, itemIcons.Count - 1);
			}
		}
		OnIconCountChanged();
	}

	private float CalculateIconScale(int iconCount)
	{
		int num = (int)rectTransform.rect.width;
		int num2 = (int)maxHeight;
		int num3 = (int)itemIconPrefabWidth;
		int num4 = num3;
		int num5 = num3 / 8;
		int num6 = Math.Max(num / num4, 1);
		int num7 = HGMath.IntDivCeil(iconCount, num6);
		while (num4 * num7 > num2)
		{
			num6++;
			num4 = Math.Min(num / num6, num3);
			num7 = HGMath.IntDivCeil(iconCount, num6);
			if (num4 <= num5)
			{
				num4 = num5;
				break;
			}
		}
		num4 = Math.Min(num4, (int)maxIconWidth);
		return (float)num4 / (float)num3;
	}

	private void OnIconCountChanged()
	{
		float num = CalculateIconScale(itemIcons.Count);
		if (num != currentIconScale)
		{
			currentIconScale = num;
			OnIconScaleChanged();
		}
	}

	private void OnIconScaleChanged()
	{
		LayoutAllIcons();
	}

	private void CalculateLayoutValues(out LayoutValues v, int iconCount)
	{
		float num = CalculateIconScale(itemIcons.Count);
		Rect rect = rectTransform.rect;
		v.width = rect.width;
		v.iconSize = itemIconPrefabWidth * num;
		v.iconsPerRow = Math.Max((int)v.width / (int)v.iconSize, 1);
		v.rowWidth = (float)v.iconsPerRow * v.iconSize;
		float num2 = (v.width - v.rowWidth) * 0.5f;
		v.rowCount = HGMath.IntDivCeil(itemIcons.Count, v.iconsPerRow);
		v.iconLocalScale = new Vector3(num, num, 1f);
		v.topLeftCorner = new Vector3(rect.xMin + num2, rect.yMax - verticalMargin);
		v.height = v.iconSize * (float)v.rowCount + verticalMargin * 2f;
	}

	private void LayoutAllIcons()
	{
		CalculateLayoutValues(out var v, itemIcons.Count);
		int num = itemIcons.Count - (v.rowCount - 1) * v.iconsPerRow;
		int i = 0;
		int num2 = 0;
		for (; i < v.rowCount; i++)
		{
			Vector3 topLeftCorner = v.topLeftCorner;
			topLeftCorner.y += (float)i * (0f - v.iconSize);
			int num3 = v.iconsPerRow;
			if (i == v.rowCount - 1)
			{
				num3 = num;
			}
			int num4 = 0;
			while (num4 < num3)
			{
				RectTransform obj = itemIcons[num2].rectTransform;
				obj.localScale = v.iconLocalScale;
				obj.localPosition = topLeftCorner;
				topLeftCorner.x += v.iconSize;
				num4++;
				num2++;
			}
		}
	}

	private void LayoutIndividualIcon(in LayoutValues layoutValues, int i)
	{
		int num = i / layoutValues.iconsPerRow;
		int num2 = i - num * layoutValues.iconsPerRow;
		Vector3 topLeftCorner = layoutValues.topLeftCorner;
		topLeftCorner.x += (float)num2 * layoutValues.iconSize;
		topLeftCorner.y += (float)num * (0f - layoutValues.iconSize);
		RectTransform obj = itemIcons[i].rectTransform;
		obj.localPosition = topLeftCorner;
		obj.localScale = layoutValues.iconLocalScale;
	}

	private void CacheComponents()
	{
		rectTransform = (RectTransform)base.transform;
	}

	public override void Awake()
	{
		base.Awake();
		CacheComponents();
		itemStacks = ItemCatalog.RequestItemStackArray();
		itemDurationPercent = new float[itemStacks.Length];
		itemRentalStacks = ItemCatalog.RequestItemStackArray();
		itemOrder = ItemCatalog.RequestItemOrderBuffer();
		disabledItems = ItemMask.Rent();
		eventSystemLocator = GetComponent<MPEventSystemLocator>();
	}

	public override void OnDestroy()
	{
		SetSubscribedInventory(null);
		ItemCatalog.ReturnItemStackArray(itemStacks);
		itemStacks = null;
		itemDurationPercent = null;
		ItemCatalog.ReturnItemStackArray(itemRentalStacks);
		itemRentalStacks = null;
		ItemCatalog.ReturnItemOrderBuffer(itemOrder);
		itemOrder = null;
		ItemMask.Return(disabledItems);
		disabledItems = null;
		(this as UIBehaviour).OnDestroy();
	}
	
	public override void OnEnable()
	{
		(this as UIBehaviour).OnEnable();
		if (inventory)
		{
			OnInventoryChanged();
			CharacterMaster component = inventory.gameObject.GetComponent<CharacterMaster>();
			if (component)
			{
				_characterBody = component.GetBody();
			}
		}
		RequestUpdateDisplay();
		LayoutAllIcons();
	}

	private void RequestUpdateDisplay()
	{
		if (!updateRequestPending)
		{
			updateRequestPending = true;
			RoR2Application.onNextUpdate += UpdateDisplay;
		}
	}

	public void UpdateDisplay()
	{
		updateRequestPending = false;
		if (!this || !base.isActiveAndEnabled)
		{
			return;
		}
		bool flag = inventory && inventory.inventoryDisabled;
		if (hideInventoryImage)
		{
			hideInventoryImage.SetActive(flag);
		}
		ItemIndex[] array = ItemCatalog.RequestItemOrderBuffer();
		int num = 0;
		if (!flag)
		{
			for (int i = 0; i < itemOrderCount; i++)
			{
				if (ItemIsVisible(itemOrder[i]) && (!inventory || disabledItems.Contains(itemOrder[i]) || inventory.GetItemCountEffective(itemOrder[i]) > 0))
				{
					array[num++] = itemOrder[i];
				}
			}
		}
		AllocateIcons(num);
		for (int j = 0; j < num; j++)
		{
			ItemIndex itemIndex = array[j];
			ItemDef itemDef = ItemCatalog.GetItemDef(itemIndex);
			ItemIcon itemIcon = itemIcons[j];
			ItemIcon.SetItemIndexArgs itemIndex2 = new ItemIcon.SetItemIndexArgs
			{
				newItemIndex = itemIndex,
				newItemCount = itemStacks[(int)itemIndex],
				newDurationPercent = itemDurationPercent[(int)itemIndex],
				isRental = (itemRentalStacks[(int)itemIndex] > 0),
				isItemDisabled = (!itemDef.ContainsTag(ItemTag.CannotDisable) && disabledItems.Contains(itemIndex))
			};
			itemIcon.SetItemIndex(itemIndex2);
		}
		ItemCatalog.ReturnItemOrderBuffer(array);
		LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		CalculateLayoutInputVertical();
	}

	public void SetItems(List<ItemIndex> newItemOrder, int[] newItemStacks)
	{
		itemOrderCount = newItemOrder.Count;
		for (int i = 0; i < itemOrderCount; i++)
		{
			itemOrder[i] = newItemOrder[i];
		}
		Array.Copy(newItemStacks, itemStacks, itemStacks.Length);
		RequestUpdateDisplay();
	}

	public void SetItems(ItemIndex[] newItemOrder, int newItemOrderCount, int[] newItemStacks)
	{
		itemOrderCount = newItemOrderCount;
		Array.Copy(newItemOrder, itemOrder, itemOrderCount);
		Array.Copy(newItemStacks, itemStacks, itemStacks.Length);
		RequestUpdateDisplay();
	}

	public void ResetItems()
	{
		itemOrderCount = 0;
		Array.Clear(itemStacks, 0, itemStacks.Length);
		Array.Clear(itemDurationPercent, 0, itemDurationPercent.Length);
		RequestUpdateDisplay();
	}

	public override void OnRectTransformDimensionsChange()
	{
		(this as UIBehaviour).OnRectTransformDimensionsChange();
		if (rectTransform)
		{
			float width = rectTransform.rect.width;
			if (width != previousWidth)
			{
				previousWidth = width;
				LayoutAllIcons();
			}
		}
	}

	public void CalculateLayoutInputHorizontal()
	{
	}

	public void CalculateLayoutInputVertical()
	{
		if (!isUninitialized)
		{
			CalculateLayoutValues(out var v, itemIcons.Count);
			preferredHeight = v.height;
		}
	}

	protected void OnValidate()
	{
		CacheComponents();
	}

	public bool SelectFirstItemIcon()
	{
		if (itemIcons.Count > 0)
		{
			eventSystem.SetSelectedObject(itemIcons[0].gameObject);
			return true;
		}
		return false;
	}

	public int GetItemCount()
	{
		return itemOrderCount;
	}*/
}