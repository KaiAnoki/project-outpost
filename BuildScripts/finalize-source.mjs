import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, extname, join, relative, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const guid = path => createHash('sha256').update('outpost-foundation/' + path.replaceAll('\\', '/')).digest('hex').slice(0, 32);
function create(path, contents) {
  const target = join(root, path);
  mkdirSync(dirname(target), { recursive: true });
  if (!existsSync(target)) writeFileSync(target, contents);
}
for (const dir of ['Art/Resources','Audio','Config/Resources','Prefabs','Scenes','Scripts/Combat','Scripts/Enemies','Scripts/Waves','Scripts/Progression','Scripts/Persistence','Scripts/Platform','Scripts/Audio','Scripts/Networking']) {
  mkdirSync(join(root, 'Assets/_Project', dir), { recursive: true });
}
for (const [kind, name] of ['Bootstrap', 'Home', 'Arena01'].entries()) {
  create(`Assets/_Project/Scenes/${name}.unity`, `%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!1 &1001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 1002}
  - component: {fileID: 1003}
  m_Layer: 0
  m_Name: ${name} Entry
  m_TagString: Untagged
  m_IsActive: 1
--- !u!4 &1002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &1003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: ${guid('Assets/_Project/Scripts/Core/SceneEntry.cs')}, type: 3}
  m_Name:
  m_EditorClassIdentifier:
  Kind: ${kind}
--- !u!1660057539 &9223372036854775807
SceneRoots:
  m_ObjectHideFlags: 0
  m_Roots:
  - {fileID: 1002}
`);
}
create('Assets/_Project/Config/Resources/PlayerConfig.asset', `%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!114 &11400000
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 0}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: ${guid('Assets/_Project/Scripts/Player/PlayerConfig.cs')}, type: 3}
  m_Name: PlayerConfig
  m_EditorClassIdentifier:
  MaxHealth: 100
  MoveSpeed: 5
  DodgeDistance: 4.5
  DodgeCooldown: 4
  DodgeDuration: 0.18
  ArenaHalfExtent: 17
  CameraTilt: 55
  CameraSize: 11
  CameraSmoothing: 0.16
`);
create('ProjectSettings/EditorBuildSettings.asset', `%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!1045 &1
EditorBuildSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 2
  m_Scenes:
${['Bootstrap', 'Home', 'Arena01'].map(name => `  - enabled: 1\n    path: Assets/_Project/Scenes/${name}.unity\n    guid: ${guid(`Assets/_Project/Scenes/${name}.unity`)}`).join('\n')}
  m_configObjects: {}
`);
function metadata(path, folder) {
  const extension = extname(path);
  let importer = 'DefaultImporter:\n  externalObjects: {}\n';
  if (extension === '.cs') importer = 'MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n';
  if (extension === '.asmdef') importer = 'AssemblyDefinitionImporter:\n  externalObjects: {}\n';
  if (extension === '.asset') importer = 'NativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 11400000\n';
  create(path + '.meta', `fileFormatVersion: 2\nguid: ${guid(path)}\n${folder ? 'folderAsset: yes\n' : ''}${importer}  userData:\n  assetBundleName:\n  assetBundleVariant:\n`);
}
function visit(directory) {
  for (const entry of readdirSync(directory, { withFileTypes: true })) {
    if (entry.name.endsWith('.meta')) continue;
    const full = join(directory, entry.name);
    const path = relative(root, full).replaceAll('\\', '/');
    metadata(path, entry.isDirectory());
    if (entry.isDirectory()) visit(full);
  }
}
visit(join(root, 'Assets'));
console.log('Created missing scene, config and metadata files. Existing files were preserved.');
