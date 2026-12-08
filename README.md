# SPT-Mini-Miyuki-UI-Hunter [SPT 4.1.6](https://sp-mod.com) 
(This is [Escape from Tarkov](https://www.escapefromtarkov.com) [SPT Client Plugin](https://sp-mod.com) )

<div>
   <h1>
       <p>
            <img src="https://raw.githubusercontent.com/notdifficult/SPT-Mini-Miyuki-UI-Hunter/main/image/LOGO.png" align="left" "> 
          <br><br>
            <img alt="" src="https://img.shields.io/github/v/release/notdifficult/SPT-Mini-Miyuki-UI-Hunter?style=flat-square&logo=github&labelColor=40405f&color=66ccff" />
            <img alt="" src="https://img.shields.io/github/downloads/notdifficult/SPT-Mini-Miyuki-UI-Hunter/total?style=flat-square&logo=github&labelColor=40405f&color=66ccff" />
          <br><br><br>
      </p>
   </h1>
   
   <br>

   > - [Main page](README.md) < You here
>    - 
   > - [Description of the mod](forge.sp-mod.com.md)
>    - 
   > - [Mod change log](mod-changelog.md)
>    - 
   > - [LICENSE](LICENSE)
>    - 
  
   <br>
    
</div>




## Requirements for building
- [SPT](https://sp-mod.com/) **4.1.6** or compatible
- .NET SDK (`netstandard2.1`-compatible) for building from source
- Minimum [Rider](https://www.jetbrains.com/rider/) version required: 2024.3
  

## How to build
- Download `this` 
- Open `./Client/SPT-Mini-Miyuki-UI-Hunter.sln` In `Rider`
- Press BuildSolution `F5` 
- Mod create >> `./Client/SPT-Mini-Miyuki-UI-Hunter.zip` <<
- Copy folder`./SPT-Mini-Miyuki-UI-Hunter.zip/BepInEx` in EFT SPT Folder `./Escape from Tarkov/BepInEx`

The PostBuild target automatically copies the compiled DLL to your SPT installation's `BepInEx\plugins\` folder.
The project also packages the mod into a distributable `SPT-Mini-Miyuki-UI-Hunter.zip` ready to be uploaded.


## Mod Resources and info

| Resource | URL |
|---|---|
| BepInEx | https://docs.bepinex.dev/ |
| SPT Client Mod Migration (4.1) | https://wiki.sp-tushonka.com/en/modding/SPT_41_Modding/Client_40_to_41 |
| SPT Wiki Modding Resources | https://wiki.sp-tushonka.com/en/modding/Modding_Resources |
