using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
	public Dictionary<InputAction, KeyCode> KeyboardMapping = new Dictionary<InputAction, KeyCode>
	{
		{
			InputAction.MoveRight,
			KeyCode.D
		},
		{
			InputAction.MoveLeft,
			KeyCode.A
		},
		{
			InputAction.MoveForward,
			KeyCode.W
		},
		{
			InputAction.MoveBackward,
			KeyCode.S
		},
		{
			InputAction.Interact,
			KeyCode.Mouse0
		},
		{
			InputAction.UseItem,
			KeyCode.Mouse1
		},
		{
			InputAction.Slot0,
			KeyCode.Alpha1
		},
		{
			InputAction.Slot1,
			KeyCode.Alpha2
		},
		{
			InputAction.Slot2,
			KeyCode.Alpha3
		},
		{
			InputAction.Run,
			KeyCode.LeftShift
		},
		{
			InputAction.LookBehind,
			KeyCode.Space
		},
		{
			InputAction.Jump,
			KeyCode.Space
		},
		{
			InputAction.PauseOrCancel,
			KeyCode.Escape
		}
	};

	private Dictionary<InputAction, bool> keyStates = new Dictionary<InputAction, bool>();

	public void Modifiy(InputAction type, KeyCode newer)
	{
		KeyboardMapping[type] = newer;
	}

	public bool GetActionKey(InputAction action)
	{
		if (KeyboardMapping.ContainsKey(action))
		{
			bool flag = ControlFreak2.CF2Input.GetKey(KeyboardMapping[action]) || (KeyboardMapping[action] == KeyCode.Mouse0 && ControlFreak2.CF2Input.GetButton("Fire1")) || (KeyboardMapping[action] == KeyCode.Mouse1 && MobileInput.Use);
			if (action == InputAction.Run || action == InputAction.LookBehind || action == InputAction.MoveForward || action == InputAction.MoveBackward || action == InputAction.MoveRight || action == InputAction.MoveLeft || action == InputAction.Interact)
			{
				return flag;
			}
			if (flag && !keyStates.ContainsKey(action))
			{
				keyStates[action] = true;
				return true;
			}
			if (!flag && keyStates.ContainsKey(action))
			{
				keyStates.Remove(action);
			}
			return false;
		}
		return false;
	}

	public bool GetActionKeyDown(InputAction action)
	{
		if (KeyboardMapping.ContainsKey(action) && (ControlFreak2.CF2Input.GetKeyDown(KeyboardMapping[action]) || (KeyboardMapping[action] == KeyCode.Mouse0 && ControlFreak2.CF2Input.GetButtonDown("Fire1")) || (KeyboardMapping[action] == KeyCode.Mouse1 && MobileInput.UseDown)))
		{
			keyStates[action] = true;
			return true;
		}
		return false;
	}

	public bool GetActionKeyUp(InputAction action)
	{
		if (KeyboardMapping.ContainsKey(action) && (ControlFreak2.CF2Input.GetKeyUp(KeyboardMapping[action]) || (KeyboardMapping[action] == KeyCode.Mouse0 && ControlFreak2.CF2Input.GetButtonUp("Fire1")) || (KeyboardMapping[action] == KeyCode.Mouse1 && MobileInput.UseUp)))
		{
			keyStates[action] = false;
			return true;
		}
		return false;
	}

	public void Save(string fileName)
	{
		string path = Application.persistentDataPath + "/Controls_" + fileName + ".xml";
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<InputMapping>));
		List<InputMapping> list = new List<InputMapping>();
		foreach (KeyValuePair<InputAction, KeyCode> item2 in KeyboardMapping)
		{
			InputMapping item = new InputMapping
			{
				Action = item2.Key,
				KeyCode = item2.Value
			};
			list.Add(item);
		}
		using StreamWriter textWriter = new StreamWriter(path);
		xmlSerializer.Serialize(textWriter, list);
	}

	public void Load(string fileName)
	{
		string path = Application.persistentDataPath + "/Controls_" + fileName + ".xml";
		string path2 = Application.persistentDataPath + "/Controls_" + fileName + ".dat";
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		if (File.Exists(path2))
		{
			FileStream fileStream = File.OpenRead(path2);
			KeyboardMapping = (Dictionary<InputAction, KeyCode>)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			File.Delete(path2);
			Save(fileName);
			return;
		}
		if (File.Exists(path))
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<InputMapping>));
			List<InputMapping> list;
			using (StreamReader textReader = new StreamReader(path))
			{
				list = (List<InputMapping>)xmlSerializer.Deserialize(textReader);
			}
			KeyboardMapping = new Dictionary<InputAction, KeyCode>();
			{
				foreach (InputMapping item in list)
				{
					KeyboardMapping.Add(item.Action, item.KeyCode);
				}
				return;
			}
		}
		SetDefaults();
		Save(fileName);
		Debug.Log("Controls_" + fileName + " doesn't exist. Loading defaults...");
	}

	public void SetDefaults()
	{
		Modifiy(InputAction.MoveRight, KeyCode.D);
		Modifiy(InputAction.MoveLeft, KeyCode.A);
		Modifiy(InputAction.MoveForward, KeyCode.W);
		Modifiy(InputAction.MoveBackward, KeyCode.S);
		Modifiy(InputAction.Interact, KeyCode.Mouse0);
		Modifiy(InputAction.UseItem, KeyCode.Mouse1);
		Modifiy(InputAction.Slot0, KeyCode.Alpha1);
		Modifiy(InputAction.Slot1, KeyCode.Alpha2);
		Modifiy(InputAction.Slot2, KeyCode.Alpha3);
		Modifiy(InputAction.Run, KeyCode.LeftShift);
		Modifiy(InputAction.LookBehind, KeyCode.Space);
		Modifiy(InputAction.Jump, KeyCode.Space);
		Modifiy(InputAction.PauseOrCancel, KeyCode.Escape);
		Debug.Log("Settings reset.");
	}
}
