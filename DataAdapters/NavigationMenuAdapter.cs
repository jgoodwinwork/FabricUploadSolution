#region using directives
using System;
using System.Collections.Generic;
using System.Data;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class NavigationMenuAdapter
    {
        // create navigation menu

        #region fields/properties
        private readonly SessionInfo si;
        #endregion

        #region constructor
        public NavigationMenuAdapter(SessionInfo si)
        {        
            this.si = si;
        }
        #endregion

        #region create navigation menu
        public DataSet GetMenu(DashboardDataSetArgs args, DashboardWorkspace workspace)
        {

            // navigation menu parameter
            string navMenuParam = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamNavMenuItems);

            // get item selected
            string selectedItem = args.NameValuePairs["SelectedItem"];
            
            // unique name for menu item
            int uniqueName = 1;

            // menu item collection
            var menu = new XFMenuItemCollection();    
            
            // child items for menu
            var menuChildren = new List<XFMenuItem>();

            // get parameter containing menu info
            // get list of name and value pair from parameter
            // name = text for menu
            // value = dashboard name
            DashboardParamDisplayInfo displayInfo = BRApi.Dashboards.Parameters.GetParameterDisplayInfo(si, false, null, workspace.UniqueID, navMenuParam);


            if (displayInfo == null) throw new ArgumentException($"Parameter '{navMenuParam}' was not found");

            // loop through and create child menu item
            foreach (var items in displayInfo.ComboBoxItemsForBoundList)
            {
                menuChildren.Add(CreateChildMenuItem(ref uniqueName, selectedItem, items.Name, items.Value));
            }
            
            // create main menu item with children
            var mainMenuItem = CreateMainMenuItem(ref uniqueName, SolutionSettings.MenuTitleNameAdmin, menuChildren);
            menu.MenuItems.Add(mainMenuItem);            
            
            return menu.CreateDataSet(si);
        }
        #endregion

        #region create main menu items
        private static XFMenuItem CreateMainMenuItem(ref int uniqueName, string headerText, List<XFMenuItem> children)
        {
            return new XFMenuItem()
            {
                UniqueName = $"{uniqueName++}",
                HeaderText = headerText,
                Background = XFColors.OSLighterGray.Name,
                IsBold = true,
                Width = SolutionSettings.NavMainMenuWidth,
                Height = SolutionSettings.NavMainMenuHeight,
                ParameterValue = headerText,
                Children = children
            };        
        }
            
        private static XFMenuItem CreateChildMenuItem(ref int uniqueName, string selectedMenuItem, string headerText, string parameterValue)
        {
            // check if selected item matches 
            var isSelected = selectedMenuItem == parameterValue;

            // create new child menu item and return
            return new XFMenuItem()
            {
                UniqueName = $"{uniqueName++}",
                HeaderText = headerText,
                Foreground = XFColors.OSCharcoalGray.Name,
                Background = XFColors.White.Name,
                IsBold = isSelected,
                Width = SolutionSettings.NavChildMenuWidth,
                PaddingTop = 3,
                PaddingBottom = 3,
                ParameterValue = parameterValue
            };        
        }
        #endregion
    }
}
