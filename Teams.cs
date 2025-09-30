using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLearnings.Plugins
{
    public class Teams : IPlugin
    {
        #region CommentedCode
        //public void Execute(IServiceProvider serviceProvider)
        //{
        //    ITracingService tracer = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
        //    IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
        //    IOrganizationServiceFactory factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
        //    IOrganizationService service = factory.CreateOrganizationService(context.UserId);
        //    tracer.Trace($@"Execution Starts:");
        //    try
        //    {
        //        if (context.InputParameters["Target"].Equals("team"))
        //        {
        //            tracer.Trace($@"Target Entity: {context.InputParameters["Target"].ToString()} and User: {context.InputParameters["UserId"].ToString()}");
        //            Entity target = (Entity)context.InputParameters["Target"];
        //            if (!context.InputParameters.Contains("UserId") || !context.InputParameters.Contains("TeamId"))
        //                throw new InvalidPluginExecutionException("UserId and TeamId are required.");

        //            Guid userId = (Guid)context.InputParameters["UserId"];
        //            Guid teamId = (Guid)context.InputParameters["TeamId"];
        //            // Check if user is already in the team
        //            var query = new QueryExpression("teammembership")
        //            {
        //                ColumnSet = new ColumnSet("systemuserid"),
        //                Criteria = new FilterExpression
        //                {
        //                    Conditions =
        //        {
        //            new ConditionExpression("systemuserid", ConditionOperator.Equal, userId),
        //            new ConditionExpression("teamid", ConditionOperator.Equal, teamId)
        //        }
        //                }
        //            };

        //            var result = service.RetrieveMultiple(query);
        //            if (result.Entities.Any())
        //            {
        //                throw new InvalidPluginExecutionException("User is already a member of the team.");
        //            }

        //            // Add user to team
        //            var addMemberRequest = new AddMembersTeamRequest
        //            {
        //                TeamId = teamId,
        //                MemberIds = new Guid[] { userId }
        //            };

        //            service.Execute(addMemberRequest);


        //        }


        //        //TODO: Do stuff
        //    }
        //    catch (Exception e)
        //    {
        //        throw new InvalidPluginExecutionException(e.Message);
        //    }
        //}

        #endregion
        public void Execute(IServiceProvider serviceProvider)
        {
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            IOrganizationServiceFactory organizationServiceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            IOrganizationService organizationService = organizationServiceFactory.CreateOrganizationService(context.UserId);
            ITracingService tracer = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            EntityReference target = (EntityReference)context.InputParameters["Target"];
            tracer.Trace($@"*****Starts Execution****** Message Name: {context.MessageName}; {target.LogicalName}");
            // Check the Message Name and the Target Entity
            if (context.MessageName == "Associate" && (target.LogicalName == "team" || target.LogicalName == "user"))
            {
                // Get the ralationships in the context
                Relationship relationShip = (Relationship)context.InputParameters["Relationship"];

                // Get Related Entities in the context
                EntityReferenceCollection relatedentities = (EntityReferenceCollection)context.InputParameters["RelatedEntities"];
                tracer.Trace($@"****Related Entities Count: {relatedentities.Count}*****");
                foreach (EntityReference relatedEntity in relatedentities)
                {
                    tracer.Trace($@"*****Related Entity:{relatedEntity.LogicalName}****");
                    // Check Related Entity Logical & Schema Name
                    //if (relatedEntity.LogicalName == "systemuser" && relationShip.SchemaName == "teammembership_association")
                    if (relatedEntity.LogicalName == "systemuser")
                    {
                        Entity _ent = organizationService.Retrieve("systemuser", relatedEntity.Id, new ColumnSet(true));
                        tracer.Trace($@"****user Name:{_ent.GetAttributeValue<string>("fullname")}*****");
                        // Get user id
                        //relatedEntity.Id;
                    }
                }
            }

            // Check the Message Name and the Target Entity
            if (context.MessageName == "Disassociate" && target.LogicalName == "teammembership_association")
            {
                // Get the ralationships in the context
                Relationship relationShip = (Relationship)context.InputParameters["Relationship"];

                // Get Related Entities in the context
                EntityReferenceCollection relatedentities = (EntityReferenceCollection)context.InputParameters["RelatedEntities"];

                foreach (EntityReference relatedEntity in relatedentities)
                {
                    // Check Related Entity Logical & Schema Name
                    if (relatedEntity.LogicalName == "systemuser" && relationShip.SchemaName == "teammembership_association")
                    {
                        // Get user id
                        //relatedEntity.Id;
                    }
                }

            }
        }
    }
}
